using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class NativeSideEffectContractTests
{
    [TestMethod]
    public void ProductAssembliesHaveOnlyReviewedNativeAndManagedIoSurfaces()
    {
        string[] imports = [
            "libc:openat", "libc:faccessat", "libc:syscall", "libc:fstat", "libc:fstat$INODE64",
            "libc:statx", "libc:fdopendir", "libc:readdir", "libc:readdir$INODE64", "libc:closedir",
            "libc:__error", "libc:__errno_location", "kernel32.dll:CreateFileW", "kernel32.dll:GetDriveTypeW",
            "kernel32.dll:GetFileType", "kernel32.dll:GetCurrentProcess", "kernel32.dll:DuplicateHandle",
            "kernel32.dll:GetFileInformationByHandle", "kernel32.dll:GetFileInformationByHandleEx", "ntdll.dll:NtOpenFile"
        ];
        foreach (var assembly in new[] { typeof(WorkspaceDiscovery).Assembly, typeof(SnapshotCommand).Assembly })
        {
            using var stream = File.OpenRead(assembly.Location);
            using var image = new PEReader(stream);
            var metadata = image.GetMetadataReader();
            foreach (var method in metadata.MethodDefinitions.Select(metadata.GetMethodDefinition))
            {
                if ((method.Attributes & MethodAttributes.PinvokeImpl) == 0)
                    continue;
                var import = method.GetImport();
                var module = metadata.GetString(metadata.GetModuleReference(import.Module).Name);
                Assert.Contains(module + ":" + metadata.GetString(import.Name), imports);
            }

            foreach (var reference in metadata.MemberReferences.Select(metadata.GetMemberReference))
            {
                if (reference.Parent.Kind != HandleKind.TypeReference)
                    continue;
                var owner = metadata.GetTypeReference((TypeReferenceHandle)reference.Parent);
                var ownerName = metadata.GetString(owner.Namespace) + "." + metadata.GetString(owner.Name);
                var member = metadata.GetString(reference.Name);
                Assert.IsFalse(ownerName is "System.IO.File" or "System.IO.Directory" or "System.IO.FileStream"
                    or "System.IO.FileInfo" or "System.IO.DirectoryInfo" or "System.Diagnostics.Process"
                    or "System.Runtime.InteropServices.NativeLibrary", $"Unreviewed I/O surface: {ownerName}.{member}");
                if (ownerName == "System.IO.RandomAccess")
                    Assert.AreEqual("Read", member);
            }
        }
    }
}
