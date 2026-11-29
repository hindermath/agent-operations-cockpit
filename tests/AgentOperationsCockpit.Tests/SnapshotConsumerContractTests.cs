using System.Globalization;
using System.Text.Json;
using AgentOperationsCockpit.Cli;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class SnapshotConsumerContractTests
{
    [TestMethod]
    public void UnknownVersionIsDetectedBeforeInterpretingAnyFacts()
    {
        using var future = JsonDocument.Parse("""{"schemaVersion":"2.0","capturedAt":"not a date"}""");
        Assert.AreEqual("UnsupportedVersion", Check(future.RootElement, FixedClock.Time, TimeSpan.FromMinutes(1)));
    }

    [TestMethod]
    public void FreshnessUsesCallerWindowAndCaptureStart()
    {
        using var capture = JsonDocument.Parse(SnapshotProjection.Json(SnapshotProjectionTests.Example()));
        Assert.AreEqual("Stale", Check(capture.RootElement, FixedClock.Time.AddMinutes(2), TimeSpan.FromMinutes(1)));
        Assert.AreEqual("Valid", Check(capture.RootElement, FixedClock.Time.AddMinutes(2), TimeSpan.FromMinutes(3)));
    }

    private static string Check(JsonElement payload, DateTimeOffset now, TimeSpan window)
    {
        if (payload.GetProperty("schemaVersion").GetString() != "1.0")
            return "UnsupportedVersion";
        SnapshotProjectionTests.VerifyShape("workspace-snapshot.schema.json", payload);
        var started = DateTimeOffset.ParseExact(payload.GetProperty("capturedAt").GetString()!,
            SnapshotProjection.TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
        return now - started > window ? "Stale" : "Valid";
    }
}
