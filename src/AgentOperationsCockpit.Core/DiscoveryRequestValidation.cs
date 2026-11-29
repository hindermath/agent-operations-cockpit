using System.Globalization;

namespace AgentOperationsCockpit.Core;

public sealed record ValidatedRequest(IReadOnlyList<AuthorisedRoot> Roots, IReadOnlyList<AuthorisedCopy> Copies,
    IReadOnlyList<string> Tools, IReadOnlyList<AuthorisedSearch> Searches, IReadOnlyList<string> ErrorCodes, bool SearchRejected);

public sealed class DiscoveryRequestValidation(IWorkspaceMetadata workspace)
{
    public ValidatedRequest Validate(CaptureRequest request)
    {
        var errors = new HashSet<string>(StringComparer.Ordinal);
        var roots = new List<AuthorisedRoot>();
        var candidates = new List<(string Id, string Path)>();
        foreach (var root in request.Roots)
        {
            if (!ValidIdentifier(root.RootId) || !TryAbsolute(root.Path, out var path))
                errors.Add("ENTRY_INVALID");
            else
                candidates.Add((root.RootId!, path));
        }

        foreach (var group in candidates.Distinct().GroupBy(c => c.Id, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var grants = group.ToArray();
            if (grants.Length != 1)
            {
                errors.Add("ROOT_ID_CONFLICT");
                continue;
            }
            var target = grants[0];
            var identified = workspace.IdentifyRoot(target.Path);
            if (identified is { Status: AccessResult.Present, Value.Kind: EntryKind.Directory })
                roots.Add(new(target.Id, target.Path, identified.Value.Identity));
            else
                errors.Add("ROOT_UNAVAILABLE");
        }

        var located = new List<AuthorisedCopy>();
        var conflictedIds = new HashSet<string>(StringComparer.Ordinal);
        var claimedCopies = new List<(string Id, string RepositoryId, FileIdentity Identity)>();
        foreach (var entry in request.Repositories.Distinct())
        {
            if (!ValidIdentifier(entry.RepositoryId) || !ValidIdentifier(entry.WorkingCopyId) ||
                (entry.ReferenceRootId is not null && !ValidIdentifier(entry.ReferenceRootId)) ||
                !TryAbsolute(entry.Path, out var path))
            {
                errors.Add("ENTRY_INVALID");
                continue;
            }
            var matches = new List<(AuthorisedRoot Root, string Relative, FileIdentity Identity)>();
            foreach (var root in roots)
            {
                if (!TryRelative(root.Path, path, out var relative))
                    continue;
                var found = workspace.Inspect(root, relative);
                if (found is { Status: AccessResult.Present, Value.Kind: EntryKind.Directory })
                    matches.Add((root, relative, found.Value.Identity));
            }
            if (matches.Count == 0)
            {
                errors.Add("ACCESS_DENIED");
                continue;
            }
            if (matches.Any(match => match.Identity != matches[0].Identity))
            {
                errors.Add("ACCESS_DENIED");
                conflictedIds.Add(entry.WorkingCopyId!);
                continue;
            }
            claimedCopies.Add((entry.WorkingCopyId!, entry.RepositoryId!, matches[0].Identity));
            var selected = entry.ReferenceRootId is null && matches.Count == 1 ? matches[0] :
                matches.FirstOrDefault(candidate => candidate.Root.Id == entry.ReferenceRootId);
            if (selected.Root is null)
            {
                errors.Add("ROOT_REFERENCE_INVALID");
                conflictedIds.Add(entry.WorkingCopyId!);
                continue;
            }
            located.Add(new(entry.RepositoryId!, entry.WorkingCopyId!, selected.Root, selected.Relative, selected.Identity));
        }

        foreach (var group in claimedCopies.GroupBy(c => c.Identity))
        {
            if (group.Select(c => (c.Id, c.RepositoryId)).Distinct().Count() == 1)
                continue;
            errors.Add("WORKING_COPY_ID_CONFLICT");
            conflictedIds.UnionWith(group.Select(c => c.Id));
        }
        foreach (var group in claimedCopies.GroupBy(c => c.Id, StringComparer.Ordinal))
        {
            if (group.Select(c => c.Identity).Distinct().Count() == 1)
                continue;
            errors.Add("WORKING_COPY_ID_CONFLICT");
            conflictedIds.Add(group.Key);
        }

        var copies = new List<AuthorisedCopy>();
        foreach (var group in located.GroupBy(c => c.Id, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            if (conflictedIds.Contains(group.Key))
                continue;
            if (group.Select(c => c.Root.Id).Distinct(StringComparer.Ordinal).Count() != 1)
            {
                errors.Add("ROOT_REFERENCE_INVALID");
                continue;
            }
            copies.Add(group.OrderBy(c => c.RelativePath, StringComparer.Ordinal).First());
        }

        var searches = new List<AuthorisedSearch>();
        var searchRejected = false;
        foreach (var entry in request.ToolSearch.Distinct())
        {
            var root = roots.FirstOrDefault(root => root.Id == entry.RootId);
            var relative = OperatingSystem.IsWindows() ? entry.RelativePath?.Replace('\\', '/') : entry.RelativePath;
            if (root is null || relative is null || !ValidRelative(relative))
            {
                errors.Add("ACCESS_DENIED");
                searchRejected = true;
            }
            else
                searches.Add(new(root, relative == "." ? "" : relative));
        }

        var tools = request.Tools.Where(ValidToolName).Select(value => value!).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
        if (request.Tools.Any(value => !ValidToolName(value)))
            errors.Add("ENTRY_INVALID");

        return new(roots, copies, tools,
            searches.Distinct().OrderBy(s => s.Root.Id, StringComparer.Ordinal).ThenBy(s => s.RelativePath, StringComparer.Ordinal).ToArray(),
            errors.Order(StringComparer.Ordinal).ToArray(), searchRejected);
    }

    public static bool ValidIdentifier(string? value) =>
        value is { Length: > 0 and <= 128 } && !string.IsNullOrWhiteSpace(value) &&
        value != "." && value != ".." && value[0] != '~' &&
        !value.Any(c => c is '/' or '\\' or ':' || char.IsControl(c) ||
            char.GetUnicodeCategory(c) is UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator);

    public static bool ValidToolName(string? value) => ValidIdentifier(value) &&
        value!.Length <= 100 && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');

    public static bool ValidRelative(string value) => value is "" or "." ||
        (value.Length <= 4096 && value.Split('/').All(segment => segment.Length is > 0 and <= 255 &&
            segment is not ("." or "..") && !segment.Any(c => c is '\\' or ':' || char.IsControl(c))));

    public static bool TryAbsolute(string? value, out string result)
    {
        result = "";
        if (string.IsNullOrWhiteSpace(value) || value.Length > 4096 || value.Any(char.IsControl) ||
            !Path.IsPathFullyQualified(value) ||
            (!OperatingSystem.IsWindows() && value.Contains('\\')) ||
            (OperatingSystem.IsWindows() && (value.Length < 3 || !char.IsAsciiLetter(value[0]) || value[1] != ':')))
            return false;
        try
        {
            // Explicit grants cannot acquire rights by normalising parent components.
            var rest = value[(Path.GetPathRoot(value)?.Length ?? 0)..];
            if (rest.Split('/', '\\').Any(segment => segment is "." or ".."))
                return false;
            result = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));
            return true;
        }
        catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return false;
        }
    }

    public static bool TryRelative(string root, string target, out string relative)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        relative = "";
        if (target.Equals(root, comparison))
            return true;
        var prefix = Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar;
        if (!target.StartsWith(prefix, comparison))
            return false;
        relative = target[prefix.Length..];
        if (OperatingSystem.IsWindows())
            relative = relative.Replace('\\', '/');
        return ValidRelative(relative);
    }
}
