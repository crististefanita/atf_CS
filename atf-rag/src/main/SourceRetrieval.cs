using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Atf.Rag;

public sealed record Citation(string Path, string Sha256, int FirstLine, int LastLine, string Excerpt, int Matches);

/// <summary>Retrieves bounded, source-backed excerpts for an advisory review.</summary>
public static partial class SourceRetrieval
{
    private const int MaxSourceBytes = 262_144;
    private const int ChunkLines = 20;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly HashSet<string> ExcludedSegments = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", "artifacts", "bin", "obj", "target"
    };

    public static IReadOnlyList<Citation> Retrieve(string root, string query, int limit,
        IReadOnlyCollection<string>? declared = null)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length > 200 || limit is < 1 or > 20)
            throw new ArgumentException("RAG-QUERY: Use a focused question and request 1 to 20 citations.", nameof(query));

        var terms = Words(query);
        terms.RemoveWhere(term => term.Length <= 2 && term != "ui");
        var paths = Inventory(root, declared);
        var results = new List<Citation>();
        var buffer = new byte[MaxSourceBytes + 1];
        foreach (var path in paths)
        {
            using var stream = File.OpenRead(Path.Combine(root, path));
            int length = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
            if (length > MaxSourceBytes)
                continue;

            var bytes = buffer.AsSpan(0, length);
            var lines = ReadLines(StrictUtf8.GetString(bytes));
            var digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
            for (int first = 0; first < lines.Count; first += ChunkLines)
            {
                int last = Math.Min(first + ChunkLines, lines.Count);
                string excerpt = string.Join('\n', lines.GetRange(first, last - first));
                var sourceWords = Words(excerpt);
                int matches = terms.Count(sourceWords.Contains);
                if (matches > 0)
                    results.Add(new Citation(path, digest, first + 1, last, excerpt, matches));
            }
        }

        return results.OrderByDescending(citation => citation.Matches)
            .ThenBy(citation => citation.Path, StringComparer.Ordinal)
            .ThenBy(citation => citation.FirstLine)
            .Take(limit)
            .ToArray();
    }

    public static IReadOnlyList<string> Inventory(string root, IReadOnlyCollection<string>? declared = null)
    {
        var basePath = new DirectoryInfo(Path.GetFullPath(root));
        if (!basePath.Exists)
            throw new DirectoryNotFoundException(basePath.FullName);

        var paths = new SortedSet<string>(StringComparer.Ordinal);
        foreach (string file in new[] { "README.md", "Atf.slnx" })
            if (File.Exists(Path.Combine(basePath.FullName, file)))
                AddOwned(basePath, file, paths);

        foreach (string file in new[]
        {
            "config/atf.properties", "config/atf.yaml", "config/dotnet/Build.props", "config/dotnet/Packages.props"
        })
            if (File.Exists(Path.Combine(basePath.FullName, file)))
                AddOwned(basePath, file, paths);

        foreach (string folder in new[] { "docs", "src", "tests" })
            AddScope(basePath, Path.Combine(basePath.FullName, folder), paths);

        foreach (var module in basePath.EnumerateDirectories("atf-*"))
        {
            if (IsLink(module) || IsPrivate(module.Name))
                continue;

            AddOwned(basePath, module.Name + "/README.md", paths);
            AddScope(basePath, Path.Combine(module.FullName, "src"), paths);
        }

        foreach (string file in declared ?? [])
        {
            if (!IsCanonicalSource(basePath, file))
                throw new ArgumentException("RAG-SOURCE: Select an existing canonical public source file within the project.", nameof(declared));
            paths.Add(file);
        }

        return paths.ToArray();
    }

    private static void AddScope(DirectoryInfo root, string path, SortedSet<string> paths)
    {
        var directory = new DirectoryInfo(path);
        if (directory.Exists && !IsLink(directory))
            AddDirectory(root, directory, paths);
    }

    private static void AddDirectory(DirectoryInfo root, DirectoryInfo directory, SortedSet<string> paths)
    {
        foreach (var entry in directory.EnumerateFileSystemInfos())
        {
            if (IsLink(entry) || ExcludedSegments.Contains(entry.Name) || IsPrivate(entry.Name))
                continue;

            if (entry is DirectoryInfo child)
                AddDirectory(root, child, paths);
            else
            {
                string relative = Path.GetRelativePath(root.FullName, entry.FullName).Replace('\\', '/');
                if (relative.EndsWith(".md", StringComparison.Ordinal) || relative.EndsWith(".cs", StringComparison.Ordinal) ||
                    relative.EndsWith(".csproj", StringComparison.Ordinal))
                    paths.Add(relative);
            }
        }
    }

    private static void AddOwned(DirectoryInfo root, string file, SortedSet<string> paths)
    {
        if (IsCanonicalSource(root, file))
            paths.Add(file);
    }

    private static bool IsCanonicalSource(DirectoryInfo root, string file)
    {
        if (!SourcePath().IsMatch(file))
            return false;

        string[] parts = file.Split('/');
        if (parts.Any(part => part is "" or "." or ".." || ExcludedSegments.Contains(part) || IsPrivate(part)))
            return false;

        string path = root.FullName;
        for (int index = 0; index < parts.Length; index++)
        {
            path = Path.Combine(path, parts[index]);
            FileSystemInfo entry = index == parts.Length - 1 ? new FileInfo(path) : new DirectoryInfo(path);
            if (!entry.Exists || IsLink(entry))
                return false;
        }

        return true;
    }

    private static bool IsLink(FileSystemInfo entry) => (entry.Attributes & FileAttributes.ReparsePoint) != 0;

    private static bool IsPrivate(string name) =>
        name.Contains(".local.", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".local", StringComparison.OrdinalIgnoreCase) ||
        name.Equals(".env", StringComparison.OrdinalIgnoreCase) ||
        name.StartsWith(".env.", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".env", StringComparison.OrdinalIgnoreCase);

    private static List<string> ReadLines(string text)
    {
        var lines = new List<string>();
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } line)
            lines.Add(line);
        return lines;
    }

    private static HashSet<string> Words(string text)
    {
        string folded = Marks().Replace(text.Normalize(NormalizationForm.FormD), "");
        var words = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Word().Matches(folded))
        {
            words.Add(match.Value.ToLowerInvariant());
            foreach (string part in IdentifierBoundary().Split(match.Value))
                words.Add(part.ToLowerInvariant());
        }

        return words;
    }

    [GeneratedRegex(@"^[A-Za-z0-9_./-]+\z")]
    private static partial Regex SourcePath();

    [GeneratedRegex(@"\p{M}+")]
    private static partial Regex Marks();

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex Word();

    [GeneratedRegex(@"(?<=[\p{Ll}\p{N}])(?=\p{Lu})|(?<=\p{Lu})(?=\p{Lu}\p{Ll})")]
    private static partial Regex IdentifierBoundary();
}
