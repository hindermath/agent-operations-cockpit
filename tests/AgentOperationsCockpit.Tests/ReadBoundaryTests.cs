using System.Text;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class ReadBoundaryTests
{
    [TestMethod]
    public void DirectoryOpenAdmitsFixtureAndRejectsNonDirectoryRoots()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var root = fixture.Grant(boundary, "work");
        var file = Path.Combine(root.Path, "not-a-directory");
        File.WriteAllText(file, "synthetic fixture");

        Assert.AreEqual(AccessResult.Present, boundary.List(root, "").Status);
        Assert.AreEqual(AccessResult.Denied, boundary.IdentifyRoot(file).Status);
        Assert.AreEqual(AccessResult.Denied, boundary.List(root, "..").Status);
        Assert.AreEqual(0, counts.WritableOpenAttempts);
        Assert.AreEqual(0, counts.MetadataByteReads);
    }

    [TestMethod]
    public void SecondRootIsExplicitAndPrivateFilesAreNotMetadata()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var first = fixture.Grant(boundary, "work");
        var second = fixture.Grant(boundary, "metadata");
        Directory.CreateDirectory(Path.Combine(second.Path, "git"));
        File.WriteAllText(Path.Combine(second.Path, "git", "HEAD"), "ref: refs/heads/main\n");
        File.WriteAllText(Path.Combine(second.Path, "git", "private"), "fixture marker");

        Assert.AreEqual(AccessResult.Denied, boundary.Read(first, "../metadata/git", "HEAD").Status);
        Assert.AreEqual(AccessResult.Denied, boundary.Read(second, "git", "private").Status);
        Assert.AreEqual(0, counts.MetadataByteReads);
        Assert.AreEqual("ref: refs/heads/main\n",
            Encoding.UTF8.GetString(boundary.Read(second, "git", "HEAD").Value!));
        Assert.AreEqual(1, counts.MetadataByteReads);
    }

    [TestMethod]
    public void ReplacingAnInspectedGitDirectoryCannotRedirectTheRead()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var grant = fixture.Grant(boundary, "work");
        var outside = fixture.Grant(boundary, "other");
        var git = Directory.CreateDirectory(Path.Combine(grant.Path, ".git")).FullName;
        File.WriteAllText(Path.Combine(outside.Path, "HEAD"), "private fixture marker");
        Assert.AreEqual(AccessResult.Present, boundary.Inspect(grant, ".git").Status);
        Directory.Move(git, git + "-saved");
        if (OperatingSystem.IsWindows())
        {
            // Windows CI can create junctions without the symbolic-link privilege.
            var setup = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "pwsh",
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
            };
            foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-Command",
                "$ErrorActionPreference = 'Stop'; New-Item -ItemType Junction -Path $env:AOC_FIXTURE_LINK -Target $env:AOC_FIXTURE_TARGET | Out-Null" })
                setup.ArgumentList.Add(argument);
            setup.Environment["AOC_FIXTURE_LINK"] = git;
            setup.Environment["AOC_FIXTURE_TARGET"] = outside.Path;
            using var junction = System.Diagnostics.Process.Start(setup)!;
            Assert.IsTrue(junction.WaitForExit(10_000));
            Assert.AreEqual(0, junction.ExitCode);
        }
        else
        {
            Directory.CreateSymbolicLink(git, outside.Path);
        }

        Assert.AreEqual(AccessResult.Denied, boundary.Read(grant, ".git", "HEAD").Status);
        Assert.AreEqual(0, counts.MetadataByteReads);
        // Remove the test link itself so recursive fixture disposal cannot traverse it.
        Directory.Delete(git);
    }

    [TestMethod]
    public void ReusedPathDoesNotReplaceAuthorisedRootOrCopyIdentity()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var root = fixture.Grant(boundary, "work");
        var work = Directory.CreateDirectory(Path.Combine(root.Path, "copy")).FullName;
        var copy = new AuthorisedCopy("repo", "copy", root, "copy", boundary.Inspect(root, "copy").Value!.Identity);
        Directory.Move(work, work + "-previous");
        Directory.CreateDirectory(work);
        File.WriteAllText(Path.Combine(work, ".git"), "private fixture marker");
        Assert.AreEqual(AccessResult.Denied, boundary.ReadMarker(copy).Status);

        Directory.Move(root.Path, root.Path + "-previous");
        Directory.CreateDirectory(root.Path);
        Assert.AreEqual(AccessResult.Denied, boundary.List(root, "").Status);
        Assert.AreEqual(0, counts.MetadataByteReads);
    }
}

internal sealed class LocalFixture : IDisposable
{
    private readonly string directory = GetTemporaryDirectory();
    public string DirectoryPath => directory;

    private static string GetTemporaryDirectory()
    {
        var created = Directory.CreateTempSubdirectory("aoc-raw01-").FullName;
        // macOS commonly spells the real /private/var path as /var.
        if (OperatingSystem.IsMacOS() && created.StartsWith("/var/", StringComparison.Ordinal))
            return "/private" + created;
        return created;
    }

    public AuthorisedRoot Grant(IWorkspaceMetadata boundary, string id)
    {
        var folder = Directory.CreateDirectory(Path.Combine(directory, id)).FullName;
        var result = boundary.IdentifyRoot(folder);
        Assert.AreEqual(AccessResult.Present, result.Status, "Fixture root was not admitted.");
        return new(id, folder, result.Value!.Identity);
    }

    public void Dispose() => Directory.Delete(directory, recursive: true);
}
