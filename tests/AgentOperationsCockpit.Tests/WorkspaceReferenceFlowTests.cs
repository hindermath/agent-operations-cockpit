using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class WorkspaceReferenceFlowTests
{
    [TestMethod]
    public void NativeThreeCopyCaptureIsDeterministicAndKeepsFixtureInventory()
    {
        using var data = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var root = data.Grant(boundary, "workspace");
        var copies = Enumerable.Range(1, 4).Select(number =>
            Directory.CreateDirectory(Path.Combine(root.Path, "copy-" + number)).FullName).ToArray();
        var git = new GitFixture(copies[0]);
        git.Head("ref: refs/heads/Detached");
        new GitFixture(copies[1]).Head("ref: refs/heads/other");
        new GitFixture(copies[2]).Head("ref: refs/heads/third");
        new GitFixture(copies[3]).Head("ref: refs/heads/unlisted");

        var bin = Directory.CreateDirectory(Path.Combine(root.Path, "tools")).FullName;
        var executable = OperatingSystem.IsWindows() ? "demo.exe" : "demo";
        var tool = Path.Combine(bin, executable);
        var marker = Path.Combine(data.DirectoryPath, "unexpected-launch");
        if (OperatingSystem.IsWindows())
            File.Copy(Path.Combine(Environment.SystemDirectory, "where.exe"), tool);
        else
        {
            File.WriteAllText(tool, $"#!/bin/sh\n: > '{marker}'\n");
            File.SetUnixFileMode(tool, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        }
        var original = Fingerprint(root.Path);
        var input = new CaptureRequest("Node", [new(root.Id, root.Path)],
            [new("Repo", "copy-1", copies[0], null), new("Repo", "copy-2", copies[1], root.Id),
                new("other-repo", "copy-3", copies[2], null), new("Repo", "copy-1", copies[0], null)],
            ["demo", "absent"], [new(root.Id, "tools")]);
        var discovery = new WorkspaceDiscovery(boundary, roots => new GitMetadataReader(boundary, boundary, roots),
            new ToolAvailabilityReader(boundary), new FixedClock());
        var one = discovery.Capture(input).Snapshot!;
        var two = discovery.Capture(input with { Repositories = input.Repositories.Reverse().ToArray(),
            Tools = input.Tools.Reverse().ToArray() }).Snapshot!;

        CollectionAssert.AreEqual(new[] { "copy-1", "copy-2", "copy-3" }, one.Repositories.Select(row => row.WorkingCopyId).ToArray());
        Assert.IsTrue(one.Repositories.All(row => row.WorkingTree == WorkingTree.Clean));
        Assert.AreEqual(Availability.Available, one.Tools.Single(item => item.Tool == "demo").Availability);
        Assert.AreEqual(Availability.Unavailable, one.Tools.Single(item => item.Tool == "absent").Availability);
        var payload = SnapshotProjection.Json(one);
        CollectionAssert.AreEqual(payload, SnapshotProjection.Json(two));
        Assert.IsFalse(SnapshotProjection.Text(one).Contains("unlisted", StringComparison.Ordinal));
        Assert.AreEqual(18, counts.MetadataByteReads, "Only config and two HEAD reads per selected copy and capture.");
        var after = Fingerprint(root.Path);
        Assert.AreEqual(original, after);
        Assert.IsFalse(File.Exists(marker));
        Assert.IsGreaterThan(0, counts.NativeOpenAttempts);
        Assert.AreEqual(0, counts.WritableOpenAttempts);

        var beforeDenied = counts.MetadataByteReads;
        Assert.AreEqual(AccessResult.Denied, boundary.Read(root, "copy-4/.git", "../HEAD").Status);
        int deniedTargetReads = counts.MetadataByteReads - beforeDenied;
        Assert.AreEqual(0, deniedTargetReads);

        // Written by the test harness only, after both captures and all assertions.
        if (Environment.GetEnvironmentVariable("AOC_RAW01_NATIVE_PROOF") is { Length: > 0 } proof)
            File.WriteAllText(proof, JsonSerializer.Serialize(new
            {
                payloadSha256 = Convert.ToHexStringLower(SHA256.HashData(payload)),
                fixtureBefore = original, fixtureAfter = after,
                counts.NativeOpenAttempts, counts.MetadataByteReads, counts.WritableOpenAttempts,
                deniedTargetReads, toolCanaryTriggered = File.Exists(marker)
            }));
    }

    private static string Fingerprint(string path) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(
        string.Join('\n', Directory.EnumerateFileSystemEntries(path, "*", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .Select(entry => Path.GetRelativePath(path, entry) + ":" + (Directory.Exists(entry)
                ? "directory" : Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(entry)))))))));
}
