using Atf.Governance.Policy;
using System.Security.Cryptography;
using System.Text.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
namespace Atf.Governance.Evidence;

/// <summary>Qualifies the active Shop run using its original runner result and source-owned evidence.</summary>
public static class NativeRunEvidence
{
    private const int AuditLimit = 64 * 1024 * 1024;
    private const int TrxLimit = 16 * 1024 * 1024;
    private const int HtmlLimit = 256 * 1024 * 1024;
    private const string AuditClass = "ShopUiTests";
    private const string NativeClass = "Atf.Shop.Checks.UI." + AuditClass;
    private const string Catalog = "SelectedProductKeepsItsIdentityOnTheDetailPage";
    private const string Unified = "ConfiguredGuestCompletesOneUiOnlyFlow";
    private const string GuestApi = "ConfiguredGuestCanCompletePurchase";
    private const string ExistingAccount = "ExistingAccountCanCompletePurchase";
    private const string NewAccount = "NewAccountCanCompletePurchase";
    private const string CompleteOrder = "Order confirmation";
    private static readonly XNamespace Trx = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

    public static IReadOnlyList<Finding> Inspect(string engine, string reportDirectory, string nativeTrx) =>
        Inspect(engine, reportDirectory, nativeTrx, captureAudit: null);

    internal static IReadOnlyList<Finding> Inspect(string engine, string reportDirectory, string nativeTrx,
        Action<JsonElement>? captureAudit) => Inspect(engine, reportDirectory, nativeTrx, false, false, captureAudit, out _);

    public static IReadOnlyList<Finding> InspectSelection(string engine, string reportRoot, string nativeTrx,
        out string? runId, bool sealing = false) =>
        Inspect(engine, reportRoot, nativeTrx, true, sealing, null, out runId);

    private static IReadOnlyList<Finding> Inspect(string engine, string directory, string nativeTrx,
        bool resolveSelection, bool sealing, Action<JsonElement>? captureAudit, out string? runId)
    {
        runId = null;
        if (engine is not ("playwright" or "selenium"))
            return [new("RUN-ENGINE", "audit.json", "Choose a supported engine", "Use playwright or selenium from the original application run")];

        var findings = new List<Finding>();
        bool sourceDeclared = false;
        try
        {
            using var source = Open(nativeTrx, TrxLimit);
            using var safeXml = XmlReader.Create(source, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = TrxLimit
            });
            var native = XDocument.Load(safeXml);
            runId = NativeRunId(native);
            sourceDeclared = ExecutionSource.DeclaresSource(native);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or XmlException or InvalidOperationException or ArgumentException)
        {
            // An unreadable or ambiguous result has no run identity.
        }
        if (runId is null || resolveSelection && !ValidRunId(engine, runId))
        {
            AddNative(findings);
            if (resolveSelection) return findings;
        }
        var reportDirectory = resolveSelection ? Path.Combine(directory, runId!) : directory;
        try
        {
            using var auditSource = Open(Path.Combine(reportDirectory, "audit.json"), AuditLimit);
            using var html = Open(Path.Combine(reportDirectory, "extent-report.html"), HtmlLimit);
            using var audit = JsonDocument.Parse(auditSource, new JsonDocumentOptions { MaxDepth = 24, AllowDuplicateProperties = false });
            var auditRunId = audit.RootElement.GetProperty("runId").GetString();
            CheckAudit(engine, audit.RootElement, Convert.ToHexStringLower(SHA256.HashData(html)), findings);
            if (runId is not null && runId != auditRunId) AddNative(findings);
            if (findings.Count == 0) captureAudit?.Invoke(audit.RootElement);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException or ArgumentException)
        {
            AddAudit(findings, "Original report and audit must be present, bounded and well formed");
        }

        if (findings.Count == 0)
        {
            try { ExecutionSource.VerifyRetained(engine, reportDirectory, runId!, nativeTrx, sourceDeclared && !sealing); }
            catch (Exception invalid) when (invalid is IOException or InvalidDataException or XmlException
                or JsonException or InvalidOperationException)
            {
                findings.Add(new("REPORT-SOURCE", "source-inputs.json", invalid.Message,
                    "Restore the pre-run snapshot and its original NUnit and Extent evidence"));
            }
        }
        return findings;
    }

    private static bool ValidRunId(string engine, string? runId) =>
        Regex.IsMatch(runId ?? "", @"\A" + engine + @"-[0-9]{8}-[0-9]{9}-[0-9a-f]{8}\z", RegexOptions.CultureInvariant);

    private static void CheckAudit(string engine, JsonElement root, string htmlHash, List<Finding> findings)
    {
        if (root.GetProperty("schemaVersion").GetInt32() != 1
            || root.GetProperty("engine").GetString() != engine
            || !ValidRunId(engine, root.GetProperty("runId").GetString())
            || root.GetProperty("htmlSha256").GetString() != htmlHash
            || root.GetProperty("viewportWidth").GetInt32() <= 0
            || root.GetProperty("viewportHeight").GetInt32() <= 0)
            AddAudit(findings, "Schema, engine, run identity, viewport or original HTML hash differs");

        var methods = new List<string?>();
        foreach (var test in root.GetProperty("cases").EnumerateArray())
        {
            var method = test.GetProperty("method").GetString();
            methods.Add(method);
            if (test.GetProperty("testClass").GetString() != AuditClass || test.GetProperty("outcome").GetString() != "PASS"
                || string.IsNullOrWhiteSpace(test.GetProperty("title").GetString()) || !BodyProof(test, method))
                AddAudit(findings, "A selected scenario has an incorrect fixture, terminal outcome or UI/API evidence contract");
        }
        if (!SameSelection(methods))
            AddAudit(findings, "Audit must contain each of the six owned Shop methods exactly once");
    }

    private static bool BodyProof(JsonElement test, string? method)
    {
        var requiresApi = method is GuestApi or ExistingAccount or NewAccount;
        var expectedName = method switch
        {
            Catalog => "Selected product name is preserved",
            Unified => "Order confirmation and invoice · " + CompleteOrder,
            _ => CompleteOrder
        };
        var proven = false;
        var observedApi = new List<ApiObservation>();
        foreach (var step in test.GetProperty("events").EnumerateArray())
        {
            var phase = step.GetProperty("phase").GetString();
            var kind = step.GetProperty("kind").GetString();
            var comparisons = step.GetProperty("comparisons");
            var exchanges = step.GetProperty("exchanges");
            if (phase is not ("SETUP" or "TEST BODY" or "TEARDOWN") || kind is not ("ACTION" or "VALIDATION")
                || step.GetProperty("failureType").GetString() != "" || step.GetProperty("elapsedNanos").GetInt64() < 0
                || string.IsNullOrWhiteSpace(step.GetProperty("title").GetString())
                || string.IsNullOrWhiteSpace(step.GetProperty("target").GetString()))
                return false;
            if (kind == "ACTION" && (comparisons.GetArrayLength() > 0 || exchanges.GetArrayLength() > 0))
                return false;
            if (kind == "VALIDATION" && comparisons.GetArrayLength() == 0)
                return false;
            foreach (var exchange in exchanges.EnumerateArray())
            {
                if (!requiresApi || phase == "TEARDOWN" || !ReadApi(phase, exchange, out var observation)) return false;
                observedApi.Add(observation);
            }
            if (!PassedRows(comparisons)) return false;
            if (phase == "TEST BODY" && kind == "VALIDATION" && comparisons.EnumerateArray().Any(row =>
                    row.GetProperty("name").GetString() == expectedName
                    && !string.IsNullOrWhiteSpace(row.GetProperty("expected").GetString())
                    && !string.IsNullOrWhiteSpace(row.GetProperty("actual").GetString())))
                proven = true;
        }
        return proven && (!requiresApi || CompleteApiProof(method, observedApi));
    }

    private static bool CompleteApiProof(string? method, IReadOnlyList<ApiObservation> observed)
    {
        const string body = "TEST BODY";
        const string setup = "SETUP";
        var expectedCount = method switch { GuestApi => 6, ExistingAccount => 7, _ => 8 };
        return observed.Count == expectedCount
            && HasComparison(observed, body, "GET|QUERY", "/products/search", "API search query", "API selected product belongs to search")
            && HasComparison(observed, body, "GET", "/products/{id}", "API product id", "API product name")
            && HasComparison(observed, body, "POST", "/carts/{id}", "API cart request product", "API cart request quantity")
            && HasComparison(observed, body, "GET", "/carts/{id}", "API cart contains configured line")
            && HasComparison(observed, body, "POST", "/payment/check", "API payment method", "API payment confirmation")
            && HasComparison(observed, body, "POST", method == GuestApi ? "/invoices/guest" : "/invoices",
                "API order id", "API invoice number", "UI/API invoice correlation", "API order total", "API order uses active cart")
            && (method == GuestApi || HasComparison(observed, setup, "POST", "/users/login", "API login token"))
            && (method != NewAccount || HasComparison(observed, setup, "POST", "/users/register", "Registration request route"));
    }

    private static bool ReadApi(string phase, JsonElement exchange, out ApiObservation observation)
    {
        observation = default;
        var method = exchange.GetProperty("method").GetString();
        var status = exchange.GetProperty("status").GetInt32();
        var comparisons = exchange.GetProperty("comparisons");
        var request = exchange.GetProperty("requestJson").GetString();
        if (method is not ("GET" or "QUERY" or "POST") || status is < 200 or >= 300
            || exchange.GetProperty("sequence").GetInt64() <= 0 || exchange.GetProperty("elapsedNanos").GetInt64() < 0
            || !Uri.TryCreate(exchange.GetProperty("url").GetString(), UriKind.Absolute, out var url)
            || url.Scheme != Uri.UriSchemeHttps || url.UserInfo.Length != 0 || url.Fragment.Length != 0
            || !JsonMediaType(exchange.GetProperty("contentType").GetString())
            || !JsonBody(exchange.GetProperty("responseJson").GetString())
            || request is null || method != "GET" && !JsonBody(request)
            || !PassedRows(comparisons))
            return false;

        var actualStatus = status.ToString(CultureInfo.InvariantCulture);
        var expectedStatus = url.AbsolutePath is "/users/register" or "/invoices" or "/invoices/guest" ? "HTTP 2xx" : "200";
        if (expectedStatus == "200" && status != 200) return false;
        var rows = comparisons.EnumerateArray().ToArray();
        if (rows.Count(row => row.GetProperty("name").GetString() == "API HTTP status") != 1
            || rows.Count(row => row.GetProperty("name").GetString() == "API response content type") != 1
            || !rows.Any(row => row.GetProperty("name").GetString() == "API HTTP status"
                && row.GetProperty("actual").GetString() == actualStatus
                && row.GetProperty("expected").GetString() == expectedStatus)
            || !rows.Any(row => row.GetProperty("name").GetString() == "API response content type"
                && row.GetProperty("expected").GetString() == "application/json"
                && JsonMediaType(row.GetProperty("actual").GetString())))
            return false;

        observation = new(phase, method, url.AbsolutePath, rows);
        return true;
    }

    private static bool HasComparison(IReadOnlyList<ApiObservation> observed, string phase, string methods, string route,
        params string[] names)
    {
        var verbs = methods.Split('|');
        return observed.Any(item => item.Phase == phase && verbs.Contains(item.Method) && SameRoute(item.Path, route)
            && names.All(name => HasSingleBusinessRow(item.Rows, name)));
    }

    private static bool HasSingleBusinessRow(JsonElement[] rows, string name)
    {
        var matching = rows.Where(row => row.GetProperty("name").GetString() == name).ToArray();
        return matching.Length == 1 && !string.IsNullOrWhiteSpace(matching[0].GetProperty("expected").GetString())
            && !string.IsNullOrWhiteSpace(matching[0].GetProperty("actual").GetString());
    }

    private static bool SameRoute(string path, string route)
    {
        if (!route.EndsWith("/{id}", StringComparison.Ordinal)) return path == route;
        var prefix = route[..^4];
        if (!path.StartsWith(prefix, StringComparison.Ordinal)) return false;
        var segment = path[prefix.Length..];
        return segment.Length > 0 && !segment.Contains('/') && segment != "search";
    }

    private static bool JsonMediaType(string? type) =>
        string.Equals(type?.Split(';', 2)[0].Trim(), "application/json", StringComparison.OrdinalIgnoreCase);

    private static bool JsonBody(string? source)
    {
        if (string.IsNullOrWhiteSpace(source)) return false;
        using var document = JsonDocument.Parse(source, new JsonDocumentOptions { MaxDepth = 24, AllowDuplicateProperties = false });
        var body = document.RootElement;
        return body.ValueKind == JsonValueKind.Array
            || body.ValueKind == JsonValueKind.Object
            && !(body.TryGetProperty("capture", out var capture) && capture.ValueKind == JsonValueKind.String
                && capture.GetString() == "unavailable");
    }

    private readonly record struct ApiObservation(string Phase, string Method, string Path, JsonElement[] Rows);

    private static bool PassedRows(JsonElement rows) => rows.EnumerateArray().All(row =>
        !string.IsNullOrWhiteSpace(row.GetProperty("name").GetString())
        && row.GetProperty("expected").ValueKind == JsonValueKind.String
        && row.GetProperty("actual").ValueKind == JsonValueKind.String
        && row.GetProperty("passed").ValueKind == JsonValueKind.True
        && (row.GetProperty("name").GetString() is not ("Selected product name is preserved" or "Configured product name" or "API product name")
            || row.GetProperty("expected").GetString() == row.GetProperty("actual").GetString()));

    private static string? NativeRunId(XDocument document)
    {
        var root = document.Root;
        if (root?.Name != Trx + "TestRun") return null;
        var results = root.Elements(Trx + "Results").SingleOrDefault()?.Elements().ToArray() ?? [];
        var definitions = root.Elements(Trx + "TestDefinitions").SingleOrDefault()?.Elements().ToArray() ?? [];
        var summary = root.Elements(Trx + "ResultSummary").SingleOrDefault();
        var counters = summary?.Elements(Trx + "Counters").SingleOrDefault();
        int count = TestInventoryRules.ShopMethods.Count;
        if ((string?)summary?.Attribute("outcome") is not ("Completed" or "Passed")
            || results.Length != count || definitions.Length != count
            || new[] { "total", "executed", "passed" }.Any(name => (int?)counters?.Attribute(name) != count)
            || new[] { "failed", "error", "timeout", "aborted", "inconclusive", "notRunnable", "notExecuted" }
                .Any(name => (int?)counters?.Attribute(name) != 0))
            return null;

        var identity = new Dictionary<(Guid Test, Guid Execution), string?>();
        foreach (var definition in definitions)
        {
            var method = definition.Elements(Trx + "TestMethod").SingleOrDefault();
            if (definition.Name != Trx + "UnitTest" || (string?)method?.Attribute("className") != NativeClass
                || !Guid.TryParse((string?)definition.Attribute("id"), out var testId)
                || !Guid.TryParse((string?)definition.Elements(Trx + "Execution").SingleOrDefault()?.Attribute("id"), out var executionId)
                || !identity.TryAdd((testId, executionId), (string?)method?.Attribute("name")))
                return null;
        }
        if (!SameSelection(identity.Values)) return null;
        string? runId = null;
        foreach (var result in results)
        {
            if (result.Name != Trx + "UnitTestResult" || (string?)result.Attribute("outcome") != "Passed"
                || !Guid.TryParse((string?)result.Attribute("testId"), out var testId)
                || !Guid.TryParse((string?)result.Attribute("executionId"), out var executionId)
                || !identity.Remove((testId, executionId), out var method)
                || (string?)result.Attribute("testName") != method)
                return null;
            var stamp = ReadRunStamp(result);
            if (stamp is null || runId is not null && runId != stamp) return null;
            runId = stamp;
        }
        return identity.Count == 0 ? runId : null;
    }

    private static string? ReadRunStamp(XElement result)
    {
        var stdout = result.Elements(Trx + "Output").SingleOrDefault()?.Elements(Trx + "StdOut").SingleOrDefault();
        var stamps = (stdout?.Value ?? "").Split('\n').Select(line => line.Trim())
            .Where(line => line.StartsWith("ATF_REPORT_RUN", StringComparison.Ordinal)).ToArray();
        const string prefix = "ATF_REPORT_RUN ";
        return stamps is [var stamp] && stamp.StartsWith(prefix, StringComparison.Ordinal) ? stamp[prefix.Length..] : null;
    }

    private static bool SameSelection(IEnumerable<string?> methods) =>
        methods.Order(StringComparer.Ordinal).SequenceEqual(TestInventoryRules.ShopMethods.Order(StringComparer.Ordinal));

    private static FileStream Open(string path, int limit)
    {
        var stream = File.OpenRead(path);
        if (stream.Length is > 0 && stream.Length <= limit) return stream;
        stream.Dispose();
        throw new IOException("Original evidence is empty or outside its size budget");
    }

    private static void AddAudit(List<Finding> findings, string message) => findings.Add(new("RUN-AUDIT", "audit.json", message,
        "Retain the selected engine's exact original Extent HTML and source-authored audit with named passing body comparisons"));

    private static void AddNative(List<Finding> findings) => findings.Add(new("RUN-NATIVE", "Application.trx",
        "Original TRX does not reconcile the exact six passing Shop identities, counts and report run stamp",
        "Supply the original Application.trx from a complete opt-in Shop run"));
}
