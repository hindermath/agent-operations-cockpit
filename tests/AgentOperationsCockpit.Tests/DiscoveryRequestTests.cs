using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class DiscoveryRequestTests
{
    [TestMethod]
    public void ConflictGroupsAreRejectedBeforeGitOrToolDiscovery()
    {
        var fs = new FakeWorkspace();
        var root = fs.Absolute("safe");
        var other = fs.Absolute("other");
        var rejected = fs.Absolute("rejected");
        fs.AddRoot(root, 1);
        fs.AddRoot(other, 2);
        fs.AddRoot(rejected, 3);
        fs.Add(root, "one", 4);
        fs.Add(root, "two", 5);
        fs.Add(root, "keep", 6);
        var input = new CaptureRequest("Node", [new("Ok", root), new("Conflict", other), new("Conflict", rejected)],
            [new("Repo", "shared", fs.Child(root, "one"), "Ok"), new("Repo", "shared", fs.Child(root, "two"), "Ok"),
                new("Repo", "Kept", fs.Child(root, "keep"), null), new("Repo", "Denied", fs.Child(other, "one"), "Conflict")],
            ["Demo"], [new("Conflict", "bin"), new("Ok", "bin")]);
        var capture = new WorkspaceDiscovery(fs, fs, fs, new FixedClock()).Capture(input);
        Assert.IsNotNull(capture.Snapshot);
        CollectionAssert.AreEqual(new[] { "Kept" }, capture.Snapshot.Repositories.Select(c => c.WorkingCopyId).ToArray());
        CollectionAssert.AreEqual(new[] { "Kept" }, fs.GitReads.ToArray());
        CollectionAssert.AreEqual(new[] { "Ok/bin/Demo" }, fs.ToolChecks.ToArray());
        CollectionAssert.AreEqual(new[] { root }, fs.RootLookups.ToArray());
        Assert.IsTrue(capture.Snapshot.Errors.Any(e => e.Code == "ROOT_ID_CONFLICT"));
        Assert.IsTrue(capture.Snapshot.Errors.Any(e => e.Code == "WORKING_COPY_ID_CONFLICT"));
    }

    [TestMethod]
    public void OrderedCaseSensitiveCopiesAndToolsSurviveReorderingAndDuplicates()
    {
        var fs = new FakeWorkspace();
        var root = fs.Absolute("safe");
        var nested = fs.Child(root, "nested");
        fs.AddRoot(root, 1);
        fs.AddRoot(nested, 2);
        fs.Add(root, "one", 4);
        fs.Add(root, "two", 5);
        fs.Add(root, "nested", 2);
        fs.Add(root, "nested/three", 6);
        fs.Add(nested, "three", 6);
        fs.Add(root, "unlisted", 7);
        var input = new CaptureRequest("Node", [new("Root", root), new("root", nested)],
            [new("Repo", "copy", fs.Child(root, "one"), null), new("Repo", "Copy", fs.Child(root, "two"), null),
                new("Repo", "third", fs.Child(nested, "three"), "root"), new("Repo", "copy", fs.Child(root, "one"), null)],
            ["Demo", "demo", "Demo"], [new("Root", "bin")]);
        var discovery = new WorkspaceDiscovery(fs, fs, fs, new FixedClock());
        var first = discovery.Capture(input).Snapshot!;
        var second = discovery.Capture(input with { Roots = input.Roots.Reverse().ToArray(),
            Repositories = input.Repositories.Reverse().ToArray(), Tools = input.Tools.Reverse().ToArray() }).Snapshot!;
        CollectionAssert.AreEqual(new[] { "Copy", "copy", "third", "Copy", "copy", "third" }, fs.GitReads.ToArray());
        CollectionAssert.AreEqual(first.Repositories.ToArray(), second.Repositories.ToArray());
        CollectionAssert.AreEqual(first.Tools.ToArray(), second.Tools.ToArray());
        Assert.AreEqual("root", first.Repositories.Single(copy => copy.WorkingCopyId == "third").RootId);
        CollectionAssert.AreEqual(new[] { "Demo", "demo" }, first.Tools.Select(tool => tool.Tool).ToArray());
        Assert.AreEqual(FixedClock.Time, first.CapturedAt);
        Assert.HasCount(0, first.Errors);
    }

    [TestMethod]
    public void ToolOnlyRunDoesNotReadGit()
    {
        var fs = new FakeWorkspace();
        var root = fs.Absolute("safe");
        fs.AddRoot(root, 1);
        var result = new WorkspaceDiscovery(fs, fs, fs, new FixedClock()).Capture(
            new("Node", [new("Root", root)], [], ["Demo"], [new("Root", "bin")])).Snapshot!;
        Assert.HasCount(0, fs.GitReads);
        Assert.HasCount(0, result.Repositories);
        Assert.HasCount(1, result.Tools);
    }
}

internal sealed class FixedClock : ICaptureClock
{
    internal static readonly DateTimeOffset Time = new(2026, 11, 28, 10, 30, 0, TimeSpan.Zero);
    public DateTimeOffset UtcNow => Time;
}

internal sealed class FakeWorkspace : IWorkspaceMetadata, IGitObservationReader, IToolObservationReader
{
    private readonly Dictionary<string, EntryInfo> roots = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Root, string Path), EntryInfo> files = [];
    public readonly List<string> GitReads = [], ToolChecks = [], RootLookups = [];
    public string Absolute(string name) => OperatingSystem.IsWindows() ? $@"C:\fixtures\{name}" : $"/fixtures/{name}";
    public string Child(string root, string name) => Path.Combine(root, name);
    public void AddRoot(string path, ulong id) => roots.Add(path, new(new(1, id), EntryKind.Directory));
    public void Add(string root, string path, ulong id) => files.Add((root, path), new(new(1, id), EntryKind.Directory));
    public ReadResult<EntryInfo> IdentifyRoot(string absolutePath)
    {
        RootLookups.Add(absolutePath);
        return roots.TryGetValue(absolutePath, out var result) ? new(AccessResult.Present, result) : new(AccessResult.Missing, null);
    }
    public ReadResult<EntryInfo> Inspect(AuthorisedRoot root, string relativePath) =>
        relativePath.Length == 0 ? new(AccessResult.Present, roots[root.Path]) :
        files.TryGetValue((root.Path, relativePath), out var result) ? new(AccessResult.Present, result) : new(AccessResult.Missing, null);
    public ReadResult<IReadOnlyList<string>> List(AuthorisedRoot root, string relativeDirectory) =>
        throw new AssertFailedException("Validation must not enumerate.");
    public GitFacts Observe(AuthorisedCopy copy)
    {
        GitReads.Add(copy.Id);
        return new(new(BranchState.Named, "main"), new(HeadState.Unborn), WorkingTree.Clean);
    }
    public Availability Observe(string tool, IReadOnlyList<AuthorisedSearch> directories)
    {
        ToolChecks.AddRange(directories.Select(directory => $"{directory.Root.Id}/{directory.RelativePath}/{tool}"));
        return Availability.Available;
    }
}
