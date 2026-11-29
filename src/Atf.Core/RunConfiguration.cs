using System.Globalization;
using System.Collections.Frozen;
namespace Atf.Core;

/// <summary>Immutable admission shared by direct construction and file-based configuration.</summary>
public sealed record RunConfiguration
{
    public string ProjectRoot { get; }
    public Engine Engine { get; }
    public bool Headless { get; }
    public TimeSpan Timeout { get; }
    public int Width { get; }
    public int Height { get; }
    public Uri BaseUrl { get; }
    public string? BrowserBinary { get; }
    public string? DriverBinary { get; }
    public string ReportDirectory { get; }
    public static IReadOnlySet<string> Keys { get; } = new[] { "ui.engine", "ui.headless", "ui.timeout.seconds", "ui.viewport.width", "ui.viewport.height", "app.base.url", "ui.browser.binary", "ui.driver.binary", "reports.directory" }.ToFrozenSet();
    public RunConfiguration(string projectRoot, Engine engine, bool headless, TimeSpan timeout, int width, int height, Uri baseUrl, string? browserBinary, string? driverBinary, string reportDirectory)
    {
        ProjectRoot = Path.GetFullPath(projectRoot);
        if (!Enum.IsDefined(engine)) throw new ArgumentException("ui.engine must be playwright or selenium");
        if (!baseUrl.IsAbsoluteUri || (baseUrl.Scheme != "https" && baseUrl.Scheme != "http") || string.IsNullOrEmpty(baseUrl.Host) || baseUrl.UserInfo.Length != 0) throw new ArgumentException("app.base.url requires an HTTP(S) host without embedded credentials");
        if (timeout <= TimeSpan.Zero || timeout > TimeSpan.FromSeconds(300)) throw new ArgumentException("ui.timeout.seconds must be positive and at most 300");
        if (width is < 320 or > 3840 || height is < 200 or > 2160) throw new ArgumentException("ui.viewport.width / ui.viewport.height must be within 320..3840 by 200..2160");
        if (string.IsNullOrWhiteSpace(reportDirectory)) throw new ArgumentException("Missing reports.directory");
        ReportDirectory = Path.GetFullPath(reportDirectory, ProjectRoot);
        var relative = Path.GetRelativePath(ProjectRoot, ReportDirectory);
        if (!Path.IsPathRooted(reportDirectory) && (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))) throw new ArgumentException("reports.directory escapes the project root");
        BrowserBinary = Binary("ui.browser.binary", browserBinary); DriverBinary = Binary("ui.driver.binary", driverBinary);
        Engine = engine; Headless = headless; Timeout = timeout; Width = width; Height = height; BaseUrl = baseUrl;
    }
    private string? Binary(string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var resolved = Path.GetFullPath(value, ProjectRoot);
        return File.Exists(resolved) ? resolved : throw new ArgumentException(key + " is not a file: " + resolved);
    }
    public static RunConfiguration From(string root, IReadOnlyDictionary<string, string> values)
    {
        foreach (var key in values.Keys) if (!Keys.Contains(key)) throw new ArgumentException("Unknown configuration key: " + key);
        string Required(string key) => values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : throw new ArgumentException("Missing configuration: " + key);
        int Number(string key, int min, int max) => int.TryParse(Required(key), NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number >= min && number <= max ? number : throw new ArgumentException(key + " must be an integer in " + min + ".." + max);
        var engineText = Required("ui.engine");
        if (!Enum.TryParse<Engine>(engineText, true, out var engine) || !Enum.IsDefined(engine) || int.TryParse(engineText, out _)) throw new ArgumentException("ui.engine must be playwright or selenium");
        if (!bool.TryParse(Required("ui.headless"), out var headless)) throw new ArgumentException("ui.headless must be true or false");
        if (!Uri.TryCreate(Required("app.base.url"), UriKind.Absolute, out var url)) throw new ArgumentException("app.base.url must be a valid HTTP(S) URI");
        return new(root, engine, headless, TimeSpan.FromSeconds(Number("ui.timeout.seconds", 1, 300)), Number("ui.viewport.width", 320, 3840), Number("ui.viewport.height", 200, 2160), url, values.GetValueOrDefault("ui.browser.binary"), values.GetValueOrDefault("ui.driver.binary"), Required("reports.directory"));
    }
    public static string FindRoot(string? start = null)
    {
        var configured = Environment.GetEnvironmentVariable("ATF_PROJECT_ROOT")?.Trim();
        if (string.IsNullOrEmpty(configured)) configured = null;
        for (var dir = new DirectoryInfo(Path.GetFullPath(configured ?? start ?? Environment.CurrentDirectory)); dir != null; dir = configured == null ? dir.Parent : null)
            if (File.Exists(Path.Combine(dir.FullName, "global.json")) && File.Exists(Path.Combine(dir.FullName, "config", "atf.properties"))) return dir.FullName;
        throw new InvalidOperationException("Cannot locate the project; set ATF_PROJECT_ROOT to its root directory");
    }
    public static RunConfiguration Load()
    {
        var root = FindRoot(); var values = new Dictionary<string, string>();
        foreach (var line in File.ReadLines(Path.Combine(root, "config", "atf.properties")))
        {
            var text = line.Trim(); if (text.Length == 0 || text.StartsWith('#')) continue;
            var pair = text.Split('=', 2); if (pair.Length != 2 || !values.TryAdd(pair[0].Trim(), pair[1].Trim())) throw new ArgumentException("Malformed or duplicate configuration entry: " + pair[0]);
        }
        foreach (System.Collections.DictionaryEntry item in Environment.GetEnvironmentVariables())
        {
            var name = (string)item.Key;
            if (!name.StartsWith("ATF_UI_", StringComparison.Ordinal) && name != "ATF_APP_BASE_URL" && name != "ATF_REPORTS_DIRECTORY") continue;
            var key = name[4..].ToLowerInvariant().Replace('_', '.');
            if (!Keys.Contains(key)) throw new ArgumentException("Unknown configuration key: " + key);
            values[key] = (string)item.Value!;
        }
        return From(root, values);
    }
}
