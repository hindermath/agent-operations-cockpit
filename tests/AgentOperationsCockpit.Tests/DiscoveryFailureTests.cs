using System.Text;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class DiscoveryFailureTests
{
    [TestMethod]
    [DataRow("missing", BranchState.Unavailable, "GIT_METADATA_UNAVAILABLE")]
    [DataRow("denied", BranchState.Unavailable, "GIT_METADATA_UNAVAILABLE")]
    [DataRow("changed", BranchState.Unknown, "GIT_STATE_CHANGED")]
    [DataRow("private", BranchState.Unknown, "UNSAFE_VALUE")]
    [DataRow("unproven", BranchState.Named, "GIT_FACT_UNPROVEN")]
    public void PartialFailurePreservesIdentityAndDoesNotLeakPrivateValues(string scenario, BranchState branch, string code)
    {
        const string marker = "synthetic-private-marker";
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var fs = new WorkspaceReadBoundary(counts);
        var root = fixture.Grant(fs, "work");
        var failed = Directory.CreateDirectory(Path.Combine(root.Path, "bad")).FullName;
        var good = Directory.CreateDirectory(Path.Combine(root.Path, "ok")).FullName;
        var suspect = new GitFixture(failed);
        var goodGit = new GitFixture(good);
        goodGit.Head("ref: refs/heads/main");
        if (scenario != "missing")
            suspect.Head(scenario == "private" ? $"ref: refs/heads/{marker}@local" : "ref: refs/heads/main");
        if (scenario == "unproven")
            File.WriteAllText(Path.Combine(failed, "note.txt"), marker);

        var recorded = new ObservedReads(fs, scenario);
        var discovery = new WorkspaceDiscovery(fs, allowed => new GitMetadataReader(fs, recorded, allowed),
            new ToolAvailabilityReader(fs), new FixedClock());
        var captured = discovery.Capture(new("Node", [new(root.Id, root.Path)],
            [new("Repo", "Bad", failed, root.Id), new("Repo", "Good", good, root.Id)], [], [])).Snapshot!;
        var record = captured.Repositories[0];
        Assert.AreEqual("Repo", record.RepositoryId);
        Assert.AreEqual("Bad", record.WorkingCopyId);
        Assert.AreEqual(branch, record.Branch.State);
        Assert.AreEqual(WorkingTree.Clean, captured.Repositories[1].WorkingTree);
        var diagnostic = captured.Errors.Single();
        Assert.AreEqual(code, diagnostic.Code);
        Assert.AreEqual(new ObservationReference(ObservationKind.WorkingCopy, "Bad"), diagnostic.Observation);
        if (scenario == "changed")
        {
            Assert.AreEqual(HeadState.Unknown, record.Head.State);
            Assert.AreEqual(WorkingTree.Unknown, record.WorkingTree);
        }
        Assert.IsFalse(Encoding.UTF8.GetString(SnapshotProjection.Json(captured)).Contains(marker, StringComparison.Ordinal));
        Assert.IsFalse(SnapshotProjection.Text(captured).Contains(marker, StringComparison.Ordinal));
        Assert.IsFalse(recorded.Names.Contains("note.txt", StringComparer.Ordinal));
        Assert.AreEqual(0, recorded.MarkerReads);
    }

    private sealed class ObservedReads(IGitMetadata real, string scenario) : IGitMetadata
    {
        private int headReads;
        public List<string> Names { get; } = [];
        public int MarkerReads { get; private set; }
        public ReadResult<byte[]> ReadMarker(AuthorisedCopy copy)
        {
            MarkerReads++;
            return real.ReadMarker(copy);
        }
        public ReadResult<byte[]> Read(AuthorisedRoot root, string relativeGitDirectory, string metadataName,
            FileIdentity? expectedDirectory = null)
        {
            Names.Add(metadataName);
            if (relativeGitDirectory == "bad/.git" && metadataName == "HEAD")
            {
                if (scenario == "denied")
                    return new(AccessResult.Denied, null);
                if (++headReads == 2 && scenario == "changed")
                    return new(AccessResult.Present, "ref: refs/heads/next\n"u8.ToArray());
            }
            return real.Read(root, relativeGitDirectory, metadataName, expectedDirectory);
        }
    }
}
