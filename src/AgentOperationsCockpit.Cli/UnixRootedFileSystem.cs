using System.Runtime.InteropServices;
using System.Text;
using AgentOperationsCockpit.Core;
using Microsoft.Win32.SafeHandles;

namespace AgentOperationsCockpit.Cli;

internal sealed class UnixRootedFileSystem(ReadCounts? counts) : IRootedFileSystem
{
    private static readonly bool Mac = OperatingSystem.IsMacOS();
    private static readonly bool MacX64 = Mac && RuntimeInformation.ProcessArchitecture == Architecture.X64;
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private const int DarwinNoLinks = 0x20000000, DarwinDirectory = 0x100000,
        DarwinCloseOnExec = 0x1000000, DarwinNonBlocking = 4, DarwinEventOnly = 0x8000;
    private const int LinuxPath = 0x200000, LinuxCloseOnExec = 0x80000;
    // Linux ARM64 uses the ARM open-flag ABI: x64's O_DIRECTORY is O_DIRECT on ARM64.
    private static readonly int LinuxDirectory =
        RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? 0x4000 : 0x10000;
    private const ulong NoMounts = 1, NoMagicLinks = 2, NoLinks = 4, Beneath = 8;

    public ReadResult<OpenedEntry> OpenRoot(string absolutePath)
    {
        if (!absolutePath.StartsWith('/') ||
            !WorkspaceReadBoundary.SafeRelative(absolutePath[1..].TrimEnd('/')) ||
            (!Mac && RuntimeInformation.ProcessArchitecture is not (Architecture.Arm64 or Architecture.X64)))
            return new(AccessResult.Denied, null);

        if (Mac)
            return Take(OpenAt(-2, absolutePath, DarwinNoLinks | DarwinDirectory | DarwinCloseOnExec, 0),
                OpenPurpose.List);

        // Bootstrap the explicit absolute root; a mounted explicit root is allowed.
        using var filesystemRoot = new SafeFileHandle(OpenAt(-100, "/", LinuxPath | LinuxDirectory | LinuxCloseOnExec, 0), true);
        return filesystemRoot.IsInvalid ? new(AccessResult.Denied, null) :
            Take(OpenLinux(filesystemRoot, absolutePath[1..].TrimEnd('/'), OpenPurpose.List, NoLinks | NoMagicLinks | Beneath),
                OpenPurpose.List);
    }

    public ReadResult<OpenedEntry> Open(OpenedEntry root, string relative, OpenPurpose purpose)
    {
        string name = relative.Length == 0 ? "." : relative;
        if (!Mac)
        {
            if (purpose == OpenPurpose.Read)
                return OpenLinuxBytes(root, relative);
            return Take(OpenLinux(root.Handle, name, purpose, Beneath | NoLinks | NoMagicLinks | NoMounts), purpose);
        }

        // Inspect without an ordinary data open, then verify that the data handle
        // still identifies the inspected regular file before reading any bytes.
        NativeEntry? inspected = null;
        if (purpose == OpenPurpose.Read)
        {
            var check = Open(root, relative, OpenPurpose.Inspect);
            using var preflight = check.Value;
            if (preflight is null)
                return check;
            inspected = preflight.Entry;
            if (inspected is not { Info.Kind: EntryKind.RegularFile, Links: 1 })
                return new(AccessResult.Denied, null);
        }

        int flags = DarwinNoLinks | DarwinCloseOnExec | DarwinNonBlocking |
            (purpose == OpenPurpose.List ? DarwinDirectory :
                purpose is OpenPurpose.Inspect or OpenPurpose.ExecuteCheck ? DarwinEventOnly : 0);
        var opened = Take(OpenAt(root.Handle.DangerousGetHandle().ToInt32(), name, flags, 0), purpose);
        if (opened.Value is not { } entry)
            return opened;
        if (entry.Entry.Info.Identity.Volume != root.Entry.Info.Identity.Volume ||
            (inspected is not null && entry.Entry.Info.Identity != inspected.Info.Identity))
        {
            entry.Dispose();
            return new(AccessResult.Denied, null);
        }
        if (purpose != OpenPurpose.ExecuteCheck || entry.Entry.Info.Kind != EntryKind.RegularFile)
            return opened;

        var origin = root.Handle.DangerousGetHandle().ToInt32();
        var permission = FileAccessAt(origin, name, 1, 0x810);
        var error = Marshal.GetLastPInvokeError();
        var current = Open(root, relative, OpenPurpose.Inspect);
        using var compared = current.Value;
        if (compared?.Entry.Info.Identity != entry.Entry.Info.Identity)
        {
            entry.Dispose();
            return new(AccessResult.Denied, null);
        }
        var status = permission == 0 ? ExecutableEvidence.Yes :
            error == 13 ? ExecutableEvidence.No : ExecutableEvidence.Unproven;
        return new(AccessResult.Present,
            new OpenedEntry(entry.Handle, entry.Entry with { Info = entry.Entry.Info with { Executable = status } }));
    }

    private ReadResult<OpenedEntry> OpenLinuxBytes(OpenedEntry root, string name)
    {
        var checkedFile = Take(OpenLinux(root.Handle, name, OpenPurpose.Inspect,
            Beneath | NoLinks | NoMagicLinks | NoMounts), OpenPurpose.Inspect);
        using var pinned = checkedFile.Value;
        if (pinned is null)
            return checkedFile;
        if (pinned.Entry is not { Info.Kind: EntryKind.RegularFile, Links: 1 })
            return new(AccessResult.Denied, null);
        // Reopen only our own pinned descriptor, never a pathname from the workspace.
        var opened = Take(OpenAt(-100, "/proc/self/fd/" + pinned.Handle.DangerousGetHandle().ToInt32()
            .ToString(System.Globalization.CultureInfo.InvariantCulture), LinuxCloseOnExec | 0x800, 0), OpenPurpose.Read);
        if (opened.Value is not { } readable || readable.Entry.Info.Identity == pinned.Entry.Info.Identity)
            return opened;
        readable.Dispose();
        return new(AccessResult.Denied, null);
    }

    private int OpenLinux(SafeFileHandle root, string name, OpenPurpose purpose, ulong resolve)
    {
        var how = new OpenHow { Flags = (ulong)(LinuxCloseOnExec |
            (purpose == OpenPurpose.List ? LinuxDirectory : LinuxPath)), Resolve = resolve };
        CheckOpenFlags(how.Flags);
        return (int)OpenAt2(437, root.DangerousGetHandle().ToInt32(), name.Length == 0 ? "." : name,
            ref how, (nuint)Marshal.SizeOf<OpenHow>());
    }

    private int OpenAt(int fd, string path, int flags, int mode)
    {
        CheckOpenFlags((ulong)flags);
        return OpenAtNative(fd, path, flags, mode);
    }

    private void CheckOpenFlags(ulong flags)
    {
        // O_RDONLY is zero; no creation, write, truncate or append flags are admitted.
        var allowed = Mac
            ? (ulong)(DarwinNoLinks | DarwinCloseOnExec | DarwinNonBlocking | DarwinDirectory | DarwinEventOnly)
            : (ulong)(LinuxCloseOnExec | LinuxDirectory | LinuxPath | 0x800);
        ReadOnlyOpen.Require(counts, (flags & ~allowed) == 0);
    }

    private static ReadResult<OpenedEntry> Take(int fd, OpenPurpose purpose)
    {
        if (fd < 0)
            return new(Marshal.GetLastPInvokeError() is 2 ? AccessResult.Missing : AccessResult.Denied, null);
        var handle = new SafeFileHandle(fd, true);
        var entry = Mac ? ReadDarwinStat(fd) : ReadLinuxStat(fd, purpose);
        if (entry is null || entry.Info.Kind == EntryKind.Other ||
            (purpose == OpenPurpose.List && entry.Info.Kind != EntryKind.Directory))
        {
            handle.Dispose();
            return new(AccessResult.Denied, null);
        }
        return new(AccessResult.Present, new(handle, entry));
    }

    public ReadResult<IReadOnlyList<string>> List(OpenedEntry directory)
    {
        // fdopendir owns its descriptor on success. Opening "." creates a
        // separate listing cursor without resolving a new external pathname.
        var fd = OpenAt(directory.Handle.DangerousGetHandle().ToInt32(), ".",
            Mac ? DarwinDirectory | DarwinCloseOnExec | DarwinNoLinks : LinuxDirectory | LinuxCloseOnExec, 0);
        if (fd < 0)
            return new(AccessResult.Denied, null);
        using var transfer = new SafeFileHandle(fd, true);
        var cursor = FdOpenDir(fd);
        if (cursor == IntPtr.Zero)
            return new(AccessResult.Denied, null);
        transfer.SetHandleAsInvalid();
        try
        {
            var names = new List<string>();
            while (names.Count < 16_384)
            {
                Marshal.WriteInt32(Mac ? DarwinErrno() : LinuxErrno(), 0);
                var row = MacX64 ? ReadDir64(cursor) : ReadDir(cursor);
                if (row == IntPtr.Zero)
                    return Marshal.GetLastPInvokeError() == 0 ?
                        new(AccessResult.Present, names) : new(AccessResult.Denied, null);
                int recordLength = (ushort)Marshal.ReadInt16(row, 16);
                int offset = Mac ? 21 : 19;
                int length = Mac ? (ushort)Marshal.ReadInt16(row, 18) : 0;
                if (!Mac && recordLength >= offset)
                    while (offset + length < recordLength && Marshal.ReadByte(row, offset + length) != 0)
                        length++;
                if (length is < 1 or > 1023 || offset + length >= recordLength)
                    return new(AccessResult.Denied, null);
                var bytes = new byte[length];
                Marshal.Copy(row + offset, bytes, 0, length);
                var name = Utf8.GetString(bytes);
                if (name is "." or "..")
                    continue;
                if (!WorkspaceReadBoundary.SafeSegment(name))
                    return new(AccessResult.Denied, null);
                names.Add(name);
            }
            return new(AccessResult.Denied, null);
        }
        catch (DecoderFallbackException)
        {
            return new(AccessResult.Denied, null);
        }
        finally
        {
            CloseDir(cursor);
        }
    }

    private static EntryKind Kind(int mode) => (mode & 0xf000) switch
    {
        0x4000 => EntryKind.Directory,
        0x8000 => EntryKind.RegularFile,
        _ => EntryKind.Other
    };

    private static NativeEntry? ReadDarwinStat(int fd)
    {
        DarwinStat state;
        var status = MacX64 ? DarwinFStat64(fd, out state) : DarwinFStat(fd, out state);
        return status != 0 ? null : new(new(new(state.Device, state.Inode), Kind(state.Mode)), state.Links, state.Size);
    }

    private static NativeEntry? ReadLinuxStat(int fd, OpenPurpose purpose)
    {
        const uint required = 0x305; // STATX_TYPE | STATX_NLINK | STATX_INO | STATX_SIZE
        if (StatX(fd, "", 0x1000, required, out var state) != 0 || (state.Mask & required) != required)
            return null;
        var evidence = ExecutableEvidence.Unproven;
        if (purpose == OpenPurpose.ExecuteCheck && Kind(state.Mode) == EntryKind.RegularFile)
        {
            var check = LinuxAccess(439, fd, "", 1, 0x1200);
            evidence = check == 0 ? ExecutableEvidence.Yes :
                Marshal.GetLastPInvokeError() == 13 ? ExecutableEvidence.No : ExecutableEvidence.Unproven;
        }
        return new(new(new(((ulong)state.DeviceMajor << 32) | state.DeviceMinor, state.Inode), Kind(state.Mode),
            evidence), state.Links, state.Size);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct OpenHow { public ulong Flags, Mode, Resolve; }

    [StructLayout(LayoutKind.Explicit, Size = 144)]
    private struct DarwinStat
    {
        [FieldOffset(0)] public uint Device;
        [FieldOffset(4)] public ushort Mode;
        [FieldOffset(6)] public ushort Links;
        [FieldOffset(8)] public ulong Inode;
        [FieldOffset(96)] public long Size;
    }

    [StructLayout(LayoutKind.Explicit, Size = 256)]
    private struct LinuxStat
    {
        [FieldOffset(0)] public uint Mask;
        [FieldOffset(16)] public uint Links;
        [FieldOffset(28)] public ushort Mode;
        [FieldOffset(32)] public ulong Inode;
        [FieldOffset(40)] public long Size;
        [FieldOffset(136)] public uint DeviceMajor;
        [FieldOffset(140)] public uint DeviceMinor;
    }

    [DllImport("libc", EntryPoint = "openat", SetLastError = true)]
    private static extern int OpenAtNative(int fd, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, int flags, int mode);
    [DllImport("libc", EntryPoint = "faccessat", SetLastError = true)]
    private static extern int FileAccessAt(int fd, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, int mode, int flags);
    [DllImport("libc", EntryPoint = "syscall", SetLastError = true)]
    private static extern nint OpenAt2(nint number, int fd, [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
        ref OpenHow options, nuint length);
    [DllImport("libc", EntryPoint = "syscall", SetLastError = true)]
    private static extern nint LinuxAccess(nint number, int fd, [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
        int mode, int flags);
    [DllImport("libc", EntryPoint = "fstat")]
    private static extern int DarwinFStat(int fd, out DarwinStat status);
    [DllImport("libc", EntryPoint = "fstat$INODE64")]
    private static extern int DarwinFStat64(int fd, out DarwinStat status);
    [DllImport("libc", EntryPoint = "statx")]
    private static extern int StatX(int fd, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, int flags,
        uint mask, out LinuxStat status);
    [DllImport("libc", EntryPoint = "fdopendir")]
    private static extern IntPtr FdOpenDir(int fd);
    [DllImport("libc", EntryPoint = "readdir", SetLastError = true)]
    private static extern IntPtr ReadDir(IntPtr directory);
    [DllImport("libc", EntryPoint = "readdir$INODE64", SetLastError = true)]
    private static extern IntPtr ReadDir64(IntPtr directory);
    [DllImport("libc", EntryPoint = "closedir")]
    private static extern int CloseDir(IntPtr directory);
    [DllImport("libc", EntryPoint = "__error")]
    private static extern IntPtr DarwinErrno();
    [DllImport("libc", EntryPoint = "__errno_location")]
    private static extern IntPtr LinuxErrno();
}
