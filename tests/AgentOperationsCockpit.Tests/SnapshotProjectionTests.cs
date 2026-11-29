using System.Text;
using System.Text.Json;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AgentOperationsCockpit.Tests;

[TestClass]
public sealed class SnapshotProjectionTests
{
    [TestMethod]
    public void ProjectionsShareFactsAndJsonPinsOrderAndBytes()
    {
        var model = Example();
        var json = SnapshotProjection.Json(model);
        const string expected = """{"schemaVersion":"1.0","source":"LocalDiscovery","nodeId":"Node\u003C\u00E4\u003E","capturedAt":"2026-11-28T10:30:00.0000000Z","repositories":[{"repositoryId":"Repo","workingCopyId":"Copy","rootId":"Root","branch":{"state":"Named","name":"Detached"},"head":{"state":"Unborn"},"workingTree":"Clean"}],"tools":[{"tool":"demo","availability":"Unavailable"}],"errors":[{"code":"TOOL_NOT_FOUND","message":{"de":"Werkzeug nicht gefunden.","en":"Tool not found."},"observation":{"kind":"Tool","id":"demo"}}]}""";
        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes(expected), json);
        using var parsed = JsonDocument.Parse(json);
        VerifyShape("workspace-snapshot.schema.json", parsed.RootElement);
        var display = SnapshotProjection.Text(model);
        foreach (var value in new[] { "1.0", "LocalDiscovery", "Node<ä>", "2026-11-28T10:30:00.0000000Z", "Repo",
            "Copy", "Root", "Named", "Detached", "Unborn", "Clean", "demo", "Unavailable", "TOOL_NOT_FOUND",
            "Werkzeug nicht gefunden.", "Tool not found.", "Tool" })
            StringAssert.Contains(display, value);
        Assert.IsFalse(display.Contains('\u001b'));
        Assert.IsTrue(display.IndexOf("Werkzeug nicht gefunden.", StringComparison.Ordinal) <
            display.IndexOf("Tool not found.", StringComparison.Ordinal));
    }

    [TestMethod]
    public void HostAndSandboxSharePhysicalCopyButNotNodeIdentity()
    {
        var host = Example() with { NodeId = "host" };
        var sandbox = host with { NodeId = "sandbox" };
        using var hostPayload = JsonDocument.Parse(SnapshotProjection.Json(host));
        using var sandboxPayload = JsonDocument.Parse(SnapshotProjection.Json(sandbox));
        Assert.AreNotEqual(hostPayload.RootElement.GetProperty("nodeId").GetString(),
            sandboxPayload.RootElement.GetProperty("nodeId").GetString());
        Assert.AreEqual(hostPayload.RootElement.GetProperty("repositories").GetRawText(),
            sandboxPayload.RootElement.GetProperty("repositories").GetRawText());
    }

    [TestMethod]
    public void InvalidDiagnosticReferenceIsRejectedBeforeRendering()
    {
        var source = Example();
        var invalid = source with { Errors = [DiscoveryDiagnostics.For("TOOL_NOT_FOUND", new(ObservationKind.Tool, "absent"))] };
        Assert.ThrowsExactly<InvalidOperationException>(() => SnapshotProjection.Json(invalid));
        Assert.ThrowsExactly<InvalidOperationException>(() => SnapshotProjection.Text(invalid));
    }

    internal static WorkspaceSnapshot Example() => new("Node<ä>", FixedClock.Time,
        [new("Repo", "Copy", "Root", new(BranchState.Named, "Detached"), new(HeadState.Unborn), WorkingTree.Clean)],
        [new("demo", Availability.Unavailable)],
        [DiscoveryDiagnostics.For("TOOL_NOT_FOUND", new(ObservationKind.Tool, "demo"))]);

    internal static void VerifyShape(string filename, JsonElement value)
    {
        using var schema = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "contracts", filename)));
        Assert.IsTrue(Matches(schema.RootElement, schema.RootElement, value), "Value violates the versioned JSON contract.");
    }

    // Covers exactly the assertion vocabulary of the two versioned schemas.
    // An unrecognised assertion is a test error, not silently accepted.
    private static bool Matches(JsonElement root, JsonElement rule, JsonElement value)
    {
        foreach (var item in rule.EnumerateObject())
        {
            var check = item.Value;
            switch (item.Name)
            {
                case "$schema": case "$defs": case "title": break;
                case "$ref":
                    if (!Matches(root, root.GetProperty("$defs").GetProperty(check.GetString()!.Split('/')[^1]), value))
                        return false;
                    break;
                case "type":
                    if (value.ValueKind != (check.GetString() switch
                    {
                        "object" => JsonValueKind.Object, "array" => JsonValueKind.Array,
                        "string" => JsonValueKind.String, _ => throw new AssertFailedException("Unknown schema type.")
                    })) return false;
                    break;
                case "const":
                    if (!JsonElement.DeepEquals(check, value)) return false;
                    break;
                case "enum":
                    if (!check.EnumerateArray().Any(option => JsonElement.DeepEquals(option, value))) return false;
                    break;
                case "oneOf":
                    if (check.EnumerateArray().Count(option => Matches(root, option, value)) != 1) return false;
                    break;
                case "properties":
                    foreach (var property in check.EnumerateObject())
                        if (value.TryGetProperty(property.Name, out var field) && !Matches(root, property.Value, field))
                            return false;
                    break;
                case "required":
                    if (!check.EnumerateArray().All(field => value.TryGetProperty(field.GetString()!, out _))) return false;
                    break;
                case "additionalProperties":
                    if (!check.GetBoolean() && value.EnumerateObject().Any(field => !rule.GetProperty("properties").TryGetProperty(field.Name, out _)))
                        return false;
                    break;
                case "items":
                    if (!value.EnumerateArray().All(element => Matches(root, check, element))) return false;
                    break;
                case "minItems":
                    if (value.GetArrayLength() < check.GetInt32()) return false;
                    break;
                case "maxItems":
                    if (value.GetArrayLength() > check.GetInt32()) return false;
                    break;
                case "uniqueItems":
                    if (check.GetBoolean() && value.EnumerateArray().Select(i => i.GetRawText()).Distinct().Count() != value.GetArrayLength())
                        return false;
                    break;
                case "minLength":
                    if (value.GetString()!.EnumerateRunes().Count() < check.GetInt32()) return false;
                    break;
                case "pattern":
                    if (!System.Text.RegularExpressions.Regex.IsMatch(value.GetString()!, check.GetString()!,
                        System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1))) return false;
                    break;
                case "format":
                    if (check.GetString() != "date-time" || !DateTimeOffset.TryParseExact(value.GetString(), SnapshotProjection.TimestampFormat,
                        System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out _))
                        return false;
                    break;
                case "if":
                    var clause = Matches(root, check, value) ? "then" : "else";
                    if (rule.TryGetProperty(clause, out var constraint) && !Matches(root, constraint, value)) return false;
                    break;
                case "then": case "else": break;
                case "not":
                    if (Matches(root, check, value)) return false;
                    break;
                case "allOf":
                    if (!check.EnumerateArray().All(option => Matches(root, option, value))) return false;
                    break;
                case "dependentSchemas":
                    foreach (var property in check.EnumerateObject())
                        if (value.TryGetProperty(property.Name, out _) && !Matches(root, property.Value, value))
                            return false;
                    break;
                default: throw new AssertFailedException("Unrecognised schema assertion: " + item.Name);
            }
        }
        return true;
    }
}
