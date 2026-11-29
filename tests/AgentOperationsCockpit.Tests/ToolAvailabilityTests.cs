using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class ToolAvailabilityTests
{
    [TestMethod]
    public void OnlyExplicitSearchDirectoriesAreInspectedAndToolsAreNotLaunched()
    {
        using var fixture = new LocalFixture();
        var counts = new ReadCounts();
        var boundary = new WorkspaceReadBoundary(counts);
        var grant = fixture.Grant(boundary, "work");
        var other = fixture.Grant(boundary, "private");
        Directory.CreateDirectory(Path.Combine(grant.Path, "bin"));
        var toolName = OperatingSystem.IsWindows() ? "aoc-fixture.exe" : "aoc-fixture";
        var toolPath = Path.Combine(grant.Path, "bin", toolName);
        var sideEffect = Path.Combine(grant.Path, "tool-was-run");
        if (OperatingSystem.IsWindows())
            File.Copy(Path.Combine(Environment.SystemDirectory, "where.exe"), toolPath);
        else
        {
            File.WriteAllText(toolPath, $"#!/bin/sh\n: > '{sideEffect}'\n");
            File.SetUnixFileMode(toolPath, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        }
        File.WriteAllText(Path.Combine(other.Path, toolName), "not an authorised tool");

        var reader = new ToolAvailabilityReader(boundary);
        Assert.AreEqual(Availability.Available, reader.Observe(toolName, [new(grant, "bin")]));
        Assert.AreEqual(Availability.Unavailable, reader.Observe("not-found", [new(grant, "bin")]));
        Assert.AreEqual(Availability.Unknown, reader.Observe(toolName, [new(grant, "../private")]));
        Assert.AreEqual(0, counts.MetadataByteReads);
        Assert.AreEqual(0, counts.DirectoryListings);
        Assert.IsFalse(File.Exists(sideEffect));
    }
}
