using System.Text;
using System.Text.Json;
using AgentOperationsCockpit.Cli;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class CliFailureTests
{
    private static readonly string[] JsonArgs = ["snapshot", "--format", "json"];

    [TestMethod]
    public void EmptyRootsReturnOneFatalJsonWithoutConflict()
    {
        var result = Invoke(JsonArgs, """{"nodeId":"Node","roots":[],"repositories":[],"tools":["demo"],"toolSearch":[]}""");
        AssertFatal(result, "NO_AUTHORISED_ROOT", conflict: false);
    }

    [TestMethod]
    public void AllRootsConflictedDifferFromPartialRejection()
    {
        using var fixture = new LocalFixture();
        var marker = Path.Combine(fixture.DirectoryPath, "synthetic-private-marker");
        var one = Directory.CreateDirectory(Path.Combine(marker, "one"));
        var two = Directory.CreateDirectory(Path.Combine(marker, "two"));
        var remaining = Directory.CreateDirectory(Path.Combine(fixture.DirectoryPath, "ok"));
        var conflicted = new[] { new { rootId = "same", path = one.FullName }, new { rootId = "same", path = two.FullName } };
        AssertFatal(Invoke(JsonArgs, Request(conflicted)), "NO_AUTHORISED_ROOT", conflict: true);
        var result = Invoke(JsonArgs, Request([.. conflicted, new { rootId = "ok", path = remaining.FullName }]));
        Assert.AreEqual(0, result.Exit);
        Assert.AreEqual("", result.Error);
        using var parsed = JsonDocument.Parse(result.Output);
        SnapshotProjectionTests.VerifyShape("workspace-snapshot.schema.json", parsed.RootElement);
        var diagnostics = parsed.RootElement.GetProperty("errors");
        Assert.IsTrue(diagnostics.EnumerateArray().Any(error => error.GetProperty("code").GetString() == "ROOT_ID_CONFLICT"));
        Assert.IsFalse(result.Output.Contains("synthetic-private-marker", StringComparison.Ordinal));

        static string Request<T>(T[] roots) => JsonSerializer.Serialize(new
        {
            nodeId = "Node", roots, repositories = System.Array.Empty<object>(), tools = new[] { "demo" },
            toolSearch = new[] { new { rootId = "ok", relativePath = "." } }
        });
    }

    [TestMethod]
    public void InvalidArgumentDuplicateKeysAndExtraFieldsNeverEcho()
    {
        AssertFatal(Invoke(["snapshot", "--format", "synthetic-private-marker"], ""), "INVALID_REQUEST", false);
        AssertFatal(Invoke(JsonArgs, """{"nodeId":"Node","nodeId":"Extra","roots":[],"repositories":[],"tools":["demo"],"toolSearch":[]}"""),
            "INVALID_REQUEST", false);
        AssertFatal(Invoke(JsonArgs, """{"nodeId":"Node","roots":[],"repositories":[],"tools":["demo"],"toolSearch":[],"synthetic-private-marker":0}"""),
            "INVALID_REQUEST", false);
    }

    [TestMethod]
    public void ValidCommandRendersJsonAndTextWithSameRealFacts()
    {
        using var fixture = new LocalFixture();
        var root = Directory.CreateDirectory(Path.Combine(fixture.DirectoryPath, "work")).FullName;
        var git = new GitFixture(root);
        git.Head("ref: refs/heads/Detached");
        var request = JsonSerializer.Serialize(new
        {
            nodeId = "Node", roots = new[] { new { rootId = "Root", path = root } },
            repositories = new[] { new { repositoryId = "Repo", workingCopyId = "Copy", path = root } },
            tools = new[] { "missing-demo" }, toolSearch = new[] { new { rootId = "Root", relativePath = "." } }
        });
        var json = Invoke(JsonArgs, request);
        var text = Invoke(["snapshot", "--format", "text"], request);
        Assert.AreEqual(0, json.Exit);
        Assert.AreEqual(0, text.Exit);
        Assert.AreEqual("", json.Error);
        Assert.AreEqual("", text.Error);
        using var payload = JsonDocument.Parse(json.Output);
        SnapshotProjectionTests.VerifyShape("workspace-snapshot.schema.json", payload.RootElement);
        foreach (var fact in new[] { "Named", "Detached", "Unborn", "Clean", "TOOL_NOT_FOUND", "missing-demo" })
        {
            StringAssert.Contains(json.Output, fact);
            StringAssert.Contains(text.Output, fact);
        }
        Assert.IsFalse(json.Output.Contains(fixture.DirectoryPath, StringComparison.Ordinal));
        Assert.IsFalse(text.Output.Contains(fixture.DirectoryPath, StringComparison.Ordinal));
    }

    private static (int Exit, string Output, string Error) Invoke(string[] args, string input)
    {
        using var stdin = new MemoryStream(Encoding.UTF8.GetBytes(input));
        using var stdout = new MemoryStream();
        using var stderr = new MemoryStream();
        var exit = SnapshotCommand.Run(args, stdin, stdout, stderr, new FixedClock());
        return (exit, Encoding.UTF8.GetString(stdout.ToArray()), Encoding.UTF8.GetString(stderr.ToArray()));
    }

    private static void AssertFatal((int Exit, string Output, string Error) result, string code, bool conflict)
    {
        Assert.AreEqual(2, result.Exit);
        Assert.AreEqual("", result.Output);
        using var parsed = JsonDocument.Parse(result.Error);
        SnapshotProjectionTests.VerifyShape("fatal-error.schema.json", parsed.RootElement);
        Assert.AreEqual(code, parsed.RootElement.GetProperty("code").GetString());
        Assert.AreEqual(conflict, parsed.RootElement.TryGetProperty("causes", out var causes));
        if (conflict)
            Assert.AreEqual("ROOT_ID_CONFLICT", causes[0].GetString());
        Assert.IsFalse(result.Error.Contains("synthetic-private-marker", StringComparison.Ordinal));
    }
}
