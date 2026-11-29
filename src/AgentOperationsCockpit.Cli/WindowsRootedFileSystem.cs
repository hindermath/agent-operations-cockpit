using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using AgentOperationsCockpit.Core;
using Microsoft.Win32.SafeHandles;

namespace AgentOperationsCockpit.Cli;

internal sealed class WindowsRootedFileSystem(ReadCounts? counts) : IRootedFileSystem
{
    private const uint ReadAttributes = 0x80, ReadData = 1, TraverseOrExecute = 0x20, Synchronize = 0x100000;
    private const uint DirectoryFile = 1, NonDirectoryFile = 0x40, Synchronous = 0x20, OpenReparsePoint = 0x200000;
    private const uint ReparseAttribute = 0x400, DirectoryAttribute = 0x10;
    private const uint ShareReadWrite = 3; // No share-delete while using a handle.
    private static readonly UnicodeEncoding Utf16 = new(false, false, true);

    public ReadResult<OpenedEntry> OpenRoot(string absolutePath)
    {
        if (absolutePath.Length < 3 || !char.IsAsciiLetter(absolutePath[0]) ||
            absolutePath[1] != ':' || absolutePath[2] is not ('\\' or '/') ||
            GetDriveType(absolutePath[..2] + "\\") is not (2 or 3 or 6))
            return new(AccessResult.Denied, null);
        var relative = absolutePath[3..].Replace('\\', '/').TrimEnd('/');
        if (!WorkspaceReadBoundary.SafeRelative(relative))
            return new(AccessResult.Denied, null);
        const uint openExisting = 3, flags = 0x02200000;
        const uint access = ReadAttributes | ReadData | TraverseOrExecute | Synchronize;
        ReadOnlyOpen.Require(counts, AllowedAccess(access) && openExisting == 3 && (flags & ~0x02200000U) == 0);
        var opened = Take(CreateFile("\\\\?\\" + absolutePath[..2] + "\\", access, ShareReadWrite, IntPtr.Zero,
            openExisting, flags, IntPtr.Zero));
        if (relative.Length == 0 || opened.Value is not { } volume)
            return opened;
        var result = Open(volume, relative, OpenPurpose.List);
        if (result.Value is { } entry)
            entry.Keep(volume);
        else
            volume.Dispose();
        return result;
    }

    public ReadResult<OpenedEntry> Open(OpenedEntry root, string relative, OpenPurpose purpose)
    {
        if (relative.Length == 0)
        {
            if (purpose is not (OpenPurpose.Inspect or OpenPurpose.List) ||
                !DuplicateHandle(GetCurrentProcess(), root.Handle, GetCurrentProcess(), out var duplicate, 0, false, 2))
                return new(AccessResult.Denied, null);
            return Take(duplicate);
        }
        string[] parts = relative.Split('/');
        var parents = new ParentHandles();
        try
        {
            var parent = root;
            for (var i = 0; i < parts.Length - 1; i++)
            {
                var found = OpenChild(parent, parts[i], ReadAttributes | TraverseOrExecute, DirectoryFile);
                if (found.Value is not { } nested)
                    return found;
                parents.Add(nested);
                parent = nested;
            }

            var name = parts[^1];
            var access = ReadAttributes | purpose switch
            {
                OpenPurpose.List => ReadData | TraverseOrExecute,
                OpenPurpose.Read => ReadData,
                OpenPurpose.ExecuteCheck => TraverseOrExecute,
                _ => 0U
            };
            var kind = purpose switch
            {
                OpenPurpose.List => DirectoryFile,
                OpenPurpose.Read or OpenPurpose.ExecuteCheck => NonDirectoryFile,
                _ => 0U
            };
            var result = OpenChild(parent, name, access, kind);
            if (purpose == OpenPurpose.ExecuteCheck && result.Status == AccessResult.Denied)
                return WithExecutable(OpenChild(parent, name, ReadAttributes, 0), ExecutableEvidence.No, parents);

            var hasExecutableName = name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ||
                name.EndsWith(".com", StringComparison.OrdinalIgnoreCase);
            if (purpose == OpenPurpose.ExecuteCheck)
                return WithExecutable(result, hasExecutableName ? ExecutableEvidence.Yes : ExecutableEvidence.Unproven, parents);
            return WithExecutable(result, ExecutableEvidence.Unproven, parents);
        }
        finally
        {
            if (!parents.Transferred)
                parents.Dispose();
        }
    }

    private static ReadResult<OpenedEntry> WithExecutable(ReadResult<OpenedEntry> result,
        ExecutableEvidence executable, ParentHandles parents)
    {
        if (result.Value is not { } entry)
            return result;
        parents.Transferred = true;
        return new(AccessResult.Present,
            new(entry.Handle, entry.Entry with { Info = entry.Entry.Info with { Executable = executable } }, parents));
    }

    private ReadResult<OpenedEntry> OpenChild(OpenedEntry parent, string name, uint access, uint kind)
    {
        // An NT relative open never reinterprets a string as a Win32 device or
        // a drive-qualified path. The kernel refuses reparse traversal.
        var chars = Marshal.StringToHGlobalUni(name);
        var descriptor = IntPtr.Zero;
        try
        {
            var length = checked((ushort)(name.Length * sizeof(char)));
            var unicode = new UnicodeString { Length = length, MaxLength = (ushort)(length + 2), Buffer = chars };
            descriptor = Marshal.AllocHGlobal(Marshal.SizeOf<UnicodeString>());
            Marshal.StructureToPtr(unicode, descriptor, false);
            var attributes = new ObjectAttributes
            {
                Length = (uint)Marshal.SizeOf<ObjectAttributes>(),
                Root = parent.Handle.DangerousGetHandle(),
                Name = descriptor,
                Attributes = 0x1040 // OBJ_DONT_REPARSE | OBJ_CASE_INSENSITIVE
            };
            var options = Synchronous | OpenReparsePoint | kind;
            ReadOnlyOpen.Require(counts, AllowedAccess(access | Synchronize) &&
                (options & ~(Synchronous | OpenReparsePoint | DirectoryFile | NonDirectoryFile)) == 0);
            int status = NtOpenFile(out var handle, access | Synchronize, ref attributes, out _, ShareReadWrite, options);
            if (status < 0)
            {
                handle?.Dispose();
                return new(status is unchecked((int)0xC0000034) or unchecked((int)0xC000003A)
                    ? AccessResult.Missing : AccessResult.Denied, null);
            }
            var result = Take(handle);
            if (result.Value is not { } entry || entry.Entry.Info.Identity.Volume == parent.Entry.Info.Identity.Volume)
                return result;
            entry.Dispose();
            return new(AccessResult.Denied, null);
        }
        finally
        {
            Marshal.FreeHGlobal(descriptor);
            Marshal.FreeHGlobal(chars);
        }
    }

    private static bool AllowedAccess(uint access) =>
        (access & ~(ReadAttributes | ReadData | TraverseOrExecute | Synchronize)) == 0;

    private static ReadResult<OpenedEntry> Take(SafeFileHandle handle)
    {
        if (handle.IsInvalid || GetFileType(handle) != 1 || !GetInformation(handle, out var info) ||
            !GetFileId(handle, 18, out var id, 24) ||
            (info.Attributes & ReparseAttribute) != 0)
        {
            handle.Dispose();
            return new(AccessResult.Denied, null);
        }
        var identity = new FileIdentity(id.VolumeSerial, id.FileIdLow, id.FileIdHigh);
        var kind = (info.Attributes & DirectoryAttribute) != 0 ? EntryKind.Directory : EntryKind.RegularFile;
        return new(AccessResult.Present, new(handle,
            new(new(identity, kind), info.LinkCount, ((long)info.SizeHigh << 32) | info.SizeLow)));
    }

    public ReadResult<IReadOnlyList<string>> List(OpenedEntry directory)
    {
        var data = new byte[64 * 1024];
        var names = new List<string>();
        var request = 15; // FileFullDirectoryRestartInfo
        try
        {
            while (GetDirectoryInformation(directory.Handle, request, data, (uint)data.Length))
            {
                request = 14; // FileFullDirectoryInfo
                for (int offset = 0; ;)
                {
                    var frame = data.AsSpan(offset);
                    if (frame.Length < 68)
                        return new(AccessResult.Denied, null);
                    uint next = BinaryPrimitives.ReadUInt32LittleEndian(frame);
                    uint size = BinaryPrimitives.ReadUInt32LittleEndian(frame[60..]);
                    if (size is 0 or > 510 || size % 2 != 0 || size > frame.Length - 68)
                        return new(AccessResult.Denied, null);
                    var name = Utf16.GetString(frame.Slice(68, (int)size));
                    if (name is not ("." or ".."))
                    {
                        if (!WorkspaceReadBoundary.SafeSegment(name) || names.Count >= 16_384)
                            return new(AccessResult.Denied, null);
                        names.Add(name);
                    }
                    if (next == 0)
                        break;
                    if (next < 68 + size || next >= frame.Length)
                        return new(AccessResult.Denied, null);
                    offset += (int)next;
                }
            }
            return Marshal.GetLastPInvokeError() == 18 ? new(AccessResult.Present, names) : new(AccessResult.Denied, null);
        }
        catch (DecoderFallbackException)
        {
            return new(AccessResult.Denied, null);
        }
    }

    private sealed class ParentHandles : IDisposable
    {
        private readonly List<OpenedEntry> entries = [];
        public bool Transferred { get; set; }
        public void Add(OpenedEntry entry) => entries.Add(entry);
        public void Dispose()
        {
            foreach (var entry in Enumerable.Reverse(entries))
                entry.Dispose();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct UnicodeString { public ushort Length, MaxLength; public IntPtr Buffer; }

    [StructLayout(LayoutKind.Sequential)]
    private struct ObjectAttributes
    {
        public uint Length;
        public IntPtr Root, Name;
        public uint Attributes;
        public IntPtr SecurityDescriptor, SecurityQualityOfService;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IoStatusBlock { public IntPtr Status, Information; }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileInformation
    {
        public uint Attributes, CreatedLow, CreatedHigh, AccessedLow, AccessedHigh, ModifiedLow, ModifiedHigh,
            VolumeSerial, SizeHigh, SizeLow, LinkCount, FileIndexHigh, FileIndexLow;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileIdInformation { public ulong VolumeSerial, FileIdLow, FileIdHigh; }

    [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    private static extern SafeFileHandle CreateFile(string path, uint desired, uint share, IntPtr security,
        uint creation, uint flags, IntPtr template);
    [DllImport("kernel32.dll", EntryPoint = "GetDriveTypeW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint GetDriveType(string root);
    [DllImport("kernel32.dll")]
    private static extern uint GetFileType(SafeFileHandle file);
    [DllImport("kernel32.dll")]
    private static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DuplicateHandle(IntPtr sourceProcess, SafeFileHandle source, IntPtr targetProcess,
        out SafeFileHandle target, uint access, [MarshalAs(UnmanagedType.Bool)] bool inherit, uint options);
    [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandle")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetInformation(SafeFileHandle file, out FileInformation information);
    [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetDirectoryInformation(SafeFileHandle file, int request, [Out] byte[] information, uint size);
    [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetFileId(SafeFileHandle file, int request, out FileIdInformation information, uint size);
    [DllImport("ntdll.dll")]
    private static extern int NtOpenFile(out SafeFileHandle handle, uint access, ref ObjectAttributes attributes,
        out IoStatusBlock status, uint share, uint options);
}
