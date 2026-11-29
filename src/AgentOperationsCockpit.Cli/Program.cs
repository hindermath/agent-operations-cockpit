using System.Text;
using System.Text.Json;
using AgentOperationsCockpit.Cli;
using AgentOperationsCockpit.Core;

return SnapshotCommand.Run(args, Console.OpenStandardInput(), Console.OpenStandardOutput(), Console.OpenStandardError());

namespace AgentOperationsCockpit.Cli
{
    public static class SnapshotCommand
    {
        public static int Run(string[] args, Stream stdin, Stream stdout, Stream stderr, ICaptureClock? clock = null)
        {
            if (args is not ["snapshot", "--format", "json" or "text"])
                return Fail(stderr, "INVALID_REQUEST", 2);
            CaptureRequest input;
            try
            {
                input = ReadRequest(stdin);
            }
            catch (Exception error) when (error is JsonException or InvalidOperationException or IOException)
            {
                return Fail(stderr, "INVALID_REQUEST", 2);
            }

            byte[] payload;
            try
            {
                var fs = new WorkspaceReadBoundary();
                var discovery = new WorkspaceDiscovery(fs, roots => new GitMetadataReader(fs, fs, roots),
                    new ToolAvailabilityReader(fs), clock ?? new SystemClock());
                var result = discovery.Capture(input);
                if (result.Snapshot is null)
                    return Fail(stderr, "NO_AUTHORISED_ROOT", 2, result.RootConflict);
                payload = args[2] == "json" ? SnapshotProjection.Json(result.Snapshot) :
                    Encoding.UTF8.GetBytes(SnapshotProjection.Text(result.Snapshot));
            }
            catch (Exception error) when (error is InvalidOperationException or ArgumentException or IOException or
                NotSupportedException or DllNotFoundException or EntryPointNotFoundException)
            {
                return Fail(stderr, "SNAPSHOT_FAILURE", 1);
            }
            try
            {
                stdout.Write(payload);
                stdout.Flush();
                return 0;
            }
            catch (Exception error) when (error is IOException or ObjectDisposedException or NotSupportedException)
            {
                return Fail(stderr, "OUTPUT_FAILURE", 1);
            }
        }

        private static CaptureRequest ReadRequest(Stream input)
        {
            const int limit = 1024 * 1024;
            using var bytes = new MemoryStream();
            var buffer = new byte[8192];
            int read;
            while ((read = input.Read(buffer)) > 0)
            {
                if (bytes.Length + read > limit)
                    throw new JsonException("Input exceeds processing limits.");
                bytes.Write(buffer, 0, read);
            }
            // Force strict UTF-8 even for ignored invalid entries.
            var source = bytes.GetBuffer().AsMemory(0, (int)bytes.Length);
            try { _ = new UTF8Encoding(false, true).GetCharCount(source.Span); }
            catch (DecoderFallbackException) { throw new JsonException("Input is not UTF-8."); }
            using var json = JsonDocument.Parse(source, new() { MaxDepth = 12, AllowDuplicateProperties = false });
            var root = json.RootElement;
            Keys(root, "nodeId", "roots", "repositories", "tools", "toolSearch");
            if (!DiscoveryRequestValidation.ValidIdentifier(String(root, "nodeId")) ||
                !Array(root, "roots", out var roots) || !Array(root, "repositories", out var repositories) ||
                !Array(root, "tools", out var tools) || !Array(root, "toolSearch", out var search) ||
                (repositories.GetArrayLength() == 0 && tools.GetArrayLength() == 0))
                throw new JsonException("Invalid request envelope.");
            return new(String(root, "nodeId")!,
                roots.EnumerateArray().Select(entry =>
                {
                    if (entry.ValueKind != JsonValueKind.Object) return new RootGrant(null, null);
                    Keys(entry, "rootId", "path");
                    return new RootGrant(String(entry, "rootId"), String(entry, "path"));
                }).ToArray(),
                repositories.EnumerateArray().Select(entry =>
                {
                    if (entry.ValueKind != JsonValueKind.Object) return new WorkingCopyRequest(null, null, null, null);
                    Keys(entry, "repositoryId", "workingCopyId", "path", "referenceRootId");
                    string? reference = null;
                    if (entry.TryGetProperty("referenceRootId", out var explicitReference))
                        reference = explicitReference.ValueKind == JsonValueKind.String ? explicitReference.GetString() : "";
                    return new WorkingCopyRequest(String(entry, "repositoryId"), String(entry, "workingCopyId"),
                        String(entry, "path"), reference);
                }).ToArray(),
                tools.EnumerateArray().Select(entry => entry.ValueKind == JsonValueKind.String ? entry.GetString() : null).ToArray(),
                search.EnumerateArray().Select(entry =>
                {
                    if (entry.ValueKind != JsonValueKind.Object) return new ToolSearch(null, null);
                    Keys(entry, "rootId", "relativePath");
                    return new ToolSearch(String(entry, "rootId"), String(entry, "relativePath"));
                }).ToArray());
        }

        private static bool Array(JsonElement parent, string name, out JsonElement result) =>
            parent.TryGetProperty(name, out result) && result.ValueKind == JsonValueKind.Array && result.GetArrayLength() <= 512;

        private static string? String(JsonElement parent, string name) =>
            parent.TryGetProperty(name, out var result) && result.ValueKind == JsonValueKind.String ? result.GetString() : null;

        private static void Keys(JsonElement group, params string[] allowed)
        {
            if (group.ValueKind != JsonValueKind.Object ||
                group.EnumerateObject().Any(item => !allowed.Contains(item.Name, StringComparer.Ordinal)))
                throw new JsonException("Unknown request property.");
        }

        private static int Fail(Stream stderr, string code, int exit, bool rootConflict = false)
        {
            try
            {
                stderr.Write(SnapshotProjection.Fatal(code, rootConflict));
                stderr.Flush();
            }
            catch (Exception error) when (error is IOException or ObjectDisposedException or NotSupportedException)
            {
                return 1;
            }
            return exit;
        }

        private sealed class SystemClock : ICaptureClock
        {
            public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
        }
    }
}
