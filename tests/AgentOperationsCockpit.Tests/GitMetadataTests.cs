using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class GitMetadataTests
{
    [TestMethod]
    [DataRow("empty", WorkingTree.Clean)]
    [DataRow("ignored", WorkingTree.Clean)]
    [DataRow("staged", WorkingTree.Dirty)]
    [DataRow("missing", WorkingTree.Dirty)]
    [DataRow("new", WorkingTree.Dirty)]
    [DataRow("present", WorkingTree.Unknown)]
    public void GitFactsUseOnlyAllowedMetadata(string scenario, WorkingTree expected)
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var root = fixture.Grant(boundary, "work");
        var git = new GitFixture(root.Path);
        bool tracked = scenario is "missing" or "present";
        var head = git.Commit(tracked);
        git.Head("ref: refs/heads/Detached");
        git.Put("refs/heads/Detached", head);
        git.Index(tracked || scenario == "staged");
        git.Put("info/exclude", scenario == "ignored" ? "scratch\n" : "");
        git.KnownIgnores();
        if (scenario is "ignored" or "new" or "present")
            File.WriteAllText(Path.Combine(root.Path, scenario == "present" ? "artifact.txt" : "scratch"), "fixture contents");

        var result = new GitMetadataReader(boundary, boundary, [root]).Observe(new("repo", "copy", root, "", root.Identity));
        Assert.AreEqual(new Branch(BranchState.Named, "Detached"), result.Branch);
        Assert.AreEqual(new Head(HeadState.Commit, head), result.Head);
        Assert.AreEqual(expected, result.WorkingTree);
        if (expected == WorkingTree.Unknown)
            Assert.AreEqual("GIT_FACT_UNPROVEN", result.Code);
        Assert.IsTrue(counts.MetadataByteReads > 0);
    }

    [TestMethod]
    public void DetachedAndUnbornAreSeparateStates()
    {
        using var fixture = new LocalFixture();
        var boundary = new WorkspaceReadBoundary();
        var root = fixture.Grant(boundary, "work");
        var git = new GitFixture(root.Path);
        var commit = git.Commit(false);
        git.Index(false);
        var reader = new GitMetadataReader(boundary, boundary, [root]);
        var copy = new AuthorisedCopy("repo", "copy", root, "", root.Identity);
        git.Head(commit);
        Assert.AreEqual(new Branch(BranchState.Detached), reader.Observe(copy).Branch);
        Assert.AreEqual(new Head(HeadState.Commit, commit), reader.Observe(copy).Head);
        git.Head("ref: refs/heads/main");
        Assert.AreEqual(new Head(HeadState.Unborn), reader.Observe(copy).Head);
    }

    [TestMethod]
    public void GitfileDoesNotGrantMetadataRights()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var root = fixture.Grant(boundary, "work");
        var second = fixture.Grant(boundary, "metadata");
        var git = new GitFixture(second.Path);
        git.Head("ref: refs/heads/main");
        File.WriteAllText(Path.Combine(root.Path, ".git"), $"gitdir: {git.GitDirectory}\n");
        var copy = new AuthorisedCopy("repo", "copy", root, "", root.Identity);
        Assert.AreEqual(WorkingTree.Unavailable, new GitMetadataReader(boundary, boundary, [root]).Observe(copy).WorkingTree);
        Assert.AreEqual(1, counts.MetadataByteReads, "Read only the authorised marker, not its private target.");
        var withGrant = new GitMetadataReader(boundary, boundary, [root, second]).Observe(copy);
        Assert.AreEqual(new Branch(BranchState.Named, "main"), withGrant.Branch);
        Assert.AreEqual(WorkingTree.Clean, withGrant.WorkingTree);
    }

    [TestMethod]
    public void LinkedWorkingCopyResolvesCommonMetadataOnlyThroughExplicitRoot()
    {
        using var fixture = new LocalFixture();
        var boundary = new WorkspaceReadBoundary();
        var copyRoot = fixture.Grant(boundary, "linked");
        var storage = fixture.Grant(boundary, "storage");
        var repository = new GitFixture(storage.Path);
        var linked = Path.Combine(repository.GitDirectory, "worktrees", "linked");
        Directory.CreateDirectory(linked);
        File.WriteAllText(Path.Combine(copyRoot.Path, ".git"), $"gitdir: {linked}\n");
        File.WriteAllText(Path.Combine(linked, "HEAD"), "ref: refs/heads/main\n");
        File.WriteAllText(Path.Combine(linked, "commondir"), "../..\n");
        var oid = repository.Commit(false);
        repository.Put("refs/heads/main", oid + "\n");
        var selected = new AuthorisedCopy("repo", "linked", copyRoot, "", copyRoot.Identity);
        var result = new GitMetadataReader(boundary, boundary, [copyRoot, storage]).Observe(selected);
        Assert.AreEqual(new Head(HeadState.Commit, oid), result.Head);
        Assert.AreEqual(WorkingTree.Clean, result.WorkingTree);
        Assert.AreEqual(WorkingTree.Unavailable,
            new GitMetadataReader(boundary, boundary, [copyRoot]).Observe(selected).WorkingTree);
    }

    [TestMethod]
    public void MalformedLooseObjectLeavesBranchAndHeadIntact()
    {
        using var fixture = new LocalFixture();
        var boundary = new WorkspaceReadBoundary();
        var root = fixture.Grant(boundary, "work");
        var git = new GitFixture(root.Path);
        var oid = git.Commit(false);
        git.Head("ref: refs/heads/main");
        git.Put("refs/heads/main", oid);
        git.Put($"objects/{oid[..2]}/{oid[2..]}", "not a compressed object");
        var result = new GitMetadataReader(boundary, boundary, [root]).Observe(new("repo", "copy", root, "", root.Identity));
        Assert.AreEqual(new Branch(BranchState.Named, "main"), result.Branch);
        Assert.AreEqual(new Head(HeadState.Commit, oid), result.Head);
        Assert.AreEqual(WorkingTree.Unknown, result.WorkingTree);
        Assert.AreEqual("GIT_FACT_UNPROVEN", result.Code);
    }
}

internal sealed class GitFixture
{
    private const string Blob = "1111111111111111111111111111111111111111";
    public string GitDirectory { get; }
    public GitFixture(string copy)
    {
        GitDirectory = Directory.CreateDirectory(Path.Combine(copy, ".git")).FullName;
        Put("config", "[core]\n\trepositoryformatversion = 0\n\tbare = false\n");
        Directory.CreateDirectory(Path.Combine(GitDirectory, "refs", "heads"));
        Directory.CreateDirectory(Path.Combine(GitDirectory, "objects"));
    }
    public void Head(string value) => Put("HEAD", value + "\n");
    public void KnownIgnores() => File.AppendAllText(Path.Combine(GitDirectory, "config"),
        $"\texcludesfile = \"{Path.Combine(GitDirectory, "info", "exclude").Replace('\\', '/')}\"\n");
    public void Put(string name, string text) => Put(name, Encoding.UTF8.GetBytes(text));
    private void Put(string name, byte[] data)
    {
        var destination = Path.Combine(GitDirectory, name);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllBytes(destination, data);
    }
    public string Commit(bool tracked)
    {
        byte[] entry = tracked ? [.. Encoding.ASCII.GetBytes("100644 artifact.txt\0"), .. Convert.FromHexString(Blob)] : [];
        var tree = Object("tree", entry);
        var author = "Fixture Author <fixture@example.invalid> 0 +0000";
        return Object("commit", Encoding.ASCII.GetBytes($"tree {tree}\nauthor {author}\ncommitter {author}\n\nfixture\n"));
    }
    private string Object(string kind, byte[] content)
    {
        byte[] value = [.. Encoding.ASCII.GetBytes($"{kind} {content.Length}\0"), .. content];
        var oid = Convert.ToHexStringLower(SHA1.HashData(value));
        using var data = new MemoryStream();
        using (var encoder = new ZLibStream(data, CompressionMode.Compress, leaveOpen: true))
            encoder.Write(value);
        Put($"objects/{oid[..2]}/{oid[2..]}", data.ToArray());
        return oid;
    }
    public void Index(bool tracked)
    {
        byte[] body = new byte[tracked ? 92 : 12];
        "DIRC"u8.CopyTo(body);
        BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(4), 2);
        if (tracked)
        {
            BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(8), 1);
            BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(36), 0x81a4);
            Convert.FromHexString(Blob).CopyTo(body, 52);
            BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(72), 12);
            "artifact.txt"u8.CopyTo(body.AsSpan(74));
        }
        Put("index", [.. body, .. SHA1.HashData(body)]);
    }
}
