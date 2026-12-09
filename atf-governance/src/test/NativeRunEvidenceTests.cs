using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Xml.Linq;
using Atf.Governance;
using Atf.Governance.Evidence;
namespace Atf.Governance.Checks;

public sealed class NativeRunEvidenceTests
{
    private static readonly XNamespace Native = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";
    private static readonly string[] Methods =
    [
        "SelectedProductKeepsItsIdentityOnTheDetailPage",
        "ExistingAccountCanCompletePurchase",
        "NewAccountCanCompletePurchase",
        "ConfiguredGuestCanCompletePurchase",
        "ConfiguredGuestCompletesOneUiOnlyFlow",
        "ConfiguredGuestCanCompletePurchaseWithUiEvidenceOnly"
    ];

    [Test]
    public void OriginalEngineAndHtmlMustOwnTheAudit()
    {
        using var run = new Fixture();
        Assert.That(run.Inspect(), Is.Empty);
        Assert.That(run.Inspect("selenium").Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        var reportRoot = Path.Combine(run.ReportDirectory, "reports");
        var selected = Directory.CreateDirectory(Path.Combine(reportRoot, run.RunId)).FullName;
        File.Copy(run.Html, Path.Combine(selected, "extent-report.html"));
        File.Copy(Path.Combine(run.ReportDirectory, "audit.json"), Path.Combine(selected, "audit.json"));
        Assert.That(NativeRunEvidence.InspectSelection("playwright", reportRoot, run.NativePath, out var admitted), Is.Empty);
        Assert.That(admitted, Is.EqualTo(run.RunId));

        using var foreign = new Fixture();
        var wrongRun = Directory.CreateDirectory(Path.Combine(reportRoot, foreign.RunId)).FullName;
        File.Copy(run.Html, Path.Combine(wrongRun, "extent-report.html"));
        File.Copy(Path.Combine(run.ReportDirectory, "audit.json"), Path.Combine(wrongRun, "audit.json"));
        Assert.That(NativeRunEvidence.InspectSelection("playwright", reportRoot, foreign.NativePath, out _)
            .Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-NATIVE" }));

        foreach (var output in run.Trx.Descendants(Native + "UnitTestResult").Elements(Native + "Output").Elements(Native + "StdOut"))
            output.Value += "\nATF_SOURCE_INPUTS " + new string('a', 64);
        run.WriteNative();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "REPORT-SOURCE" }));
        Assert.That(NativeRunEvidence.InspectSelection("playwright", reportRoot, run.NativePath, out _, sealing: true), Is.Empty);
        run.Trx = MakeNative(run.RunId);
        run.WriteNative();

        File.AppendAllText(run.Html, "<!-- entered after publication -->");
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
    }

    [Test]
    public void TrxCountersCannotReplaceActualOwnedInvocations()
    {
        using var run = new Fixture();
        Assert.That(run.Inspect(), Is.Empty);
        run.Trx.Descendants(Native + "UnitTestResult").First().SetAttributeValue("executionId", Guid.NewGuid());
        run.WriteNative();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-NATIVE" }));
        run.Trx = MakeNative(run.RunId);
        run.Trx.Descendants(Native + "UnitTestResult").Last().SetAttributeValue("outcome", "NotExecuted");
        run.WriteNative();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-NATIVE" }));
        run.Trx = MakeNative(run.RunId);
        run.WriteNative();
        Assert.That(run.Inspect(), Is.Empty);
    }

    [Test]
    public void PassingReportRequiresActualNamedBodyObservations()
    {
        using var run = new Fixture();
        Assert.That(run.Inspect(), Is.Empty);
        var firstStep = run.Audit["cases"]![0]!["events"]![0]!;
        firstStep["phase"] = "SETUP";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        firstStep["phase"] = "TEST BODY";
        firstStep["comparisons"]![0]!["actual"] = "";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        firstStep["comparisons"]![0]!["actual"] = "Unrelated product";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        firstStep["comparisons"]![0]!["actual"] = "Combination Pliers";
        var body = run.Case("ConfiguredGuestCanCompletePurchase")["events"]![0]!["comparisons"]!.AsArray();
        body.Add(MakeRow("Configured product name", "Combination Pliers", "Unrelated product", true));
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        body.RemoveAt(body.Count - 1);
        firstStep["exchanges"] = new JsonArray(new JsonObject { ["comparisons"] = new JsonArray(MakeRow("HTTP status", "200", "503", false)) });
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        firstStep["exchanges"] = new JsonArray();
        run.WriteAudit();
        Assert.That(run.Inspect(), Is.Empty);
    }

    [Test]
    public void ApiCasesRequireCapturedExchangesAndBusinessComparisonsOwnedByTheScenario()
    {
        using var run = new Fixture();
        Assert.That(run.Inspect(), Is.Empty);
        var guestBody = run.Case("ConfiguredGuestCanCompletePurchase")["events"]![0]!;
        var exchanges = guestBody["exchanges"]!.DeepClone();
        guestBody["exchanges"] = new JsonArray();
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));

        guestBody["exchanges"] = exchanges.DeepClone();
        guestBody["exchanges"]![5]!["responseJson"] = "{\"capture\":\"unavailable\"}";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));

        guestBody["exchanges"] = exchanges.DeepClone();
        var orderRows = guestBody["exchanges"]![5]!["comparisons"]!.AsArray();
        orderRows.Remove(orderRows.Single(row => row!["name"]!.GetValue<string>() == "UI/API invoice correlation"));
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));

        guestBody["exchanges"] = exchanges.DeepClone();
        guestBody["exchanges"]![5]!["url"] = "https://api.example.test/invoices";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));

        guestBody["exchanges"] = exchanges.DeepClone();
        var setup = run.Case("NewAccountCanCompletePurchase")["events"]![0]!;
        setup["phase"] = "TEST BODY";
        run.WriteAudit();
        Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }));
        setup["phase"] = "SETUP";
        run.WriteAudit();
        Assert.That(run.Inspect(), Is.Empty);
    }

    [Test]
    public void UiOnlyCaseCannotBorrowAnOtherwisePassingBrowserExchange()
    {
        using var run = new Fixture();
        var proof = run.Case("ConfiguredGuestCanCompletePurchase")["events"]![0]!["exchanges"]![5]!;
        foreach (var method in new[] { Methods[0], Methods[4], Methods[5] })
        {
            var step = run.Case(method)["events"]![0]!;
            step["exchanges"] = new JsonArray(proof.DeepClone());
            run.WriteAudit();
            Assert.That(run.Inspect().Select(finding => finding.Rule), Is.EquivalentTo(new[] { "RUN-AUDIT" }), method);
            step["exchanges"] = new JsonArray();
        }
        run.WriteAudit();
        Assert.That(run.Inspect(), Is.Empty);
    }

    [Test]
    public void AcceptedEngineReportsPreserveTheSameOwnedComparisonSequence()
    {
        using var playwright = new Fixture();
        using var selenium = new Fixture("selenium");
        using var sameEngine = new Fixture();
        Assert.That(NativeRunEvidence.Inspect("playwright", playwright.ReportDirectory, selenium.NativePath).Select(f => f.Rule),
            Is.EquivalentTo(new[] { "RUN-NATIVE" }));
        Assert.That(NativeRunEvidence.Inspect("playwright", playwright.ReportDirectory, sameEngine.NativePath).Select(f => f.Rule),
            Is.EquivalentTo(new[] { "RUN-NATIVE" }));
        var seleniumCatalog = selenium.Case(Methods[0])["events"]![0]!;
        seleniumCatalog["elapsedNanos"] = 4000;
        var playwrightCart = playwright.Case("ConfiguredGuestCanCompletePurchase")["events"]![0]!["exchanges"]!;
        var seleniumCart = selenium.Case("ConfiguredGuestCanCompletePurchase")["events"]![0]!["exchanges"]!;
        const string playwrightCartId = "01M8Z6EX91P0PKM58F607TMDTR";
        const string seleniumCartId = "01m8z79vrr7yf5a69jhn4vj7me";
        seleniumCart[2]!["url"] = "https://api.example.test/carts/" + seleniumCartId;
        seleniumCart[3]!["url"] = "https://api.example.test/carts/" + seleniumCartId;
        RecordCart(playwrightCart[5]!, playwrightCartId);
        RecordCart(seleniumCart[5]!, seleniumCartId);
        playwright.WriteAudit();
        selenium.WriteAudit();
        Assert.That(EngineRunParity.Inspect(playwright.ReportDirectory, playwright.NativePath,
            selenium.ReportDirectory, selenium.NativePath), Is.Empty);

        seleniumCatalog["title"] = "Unrelated stable checkpoint";
        selenium.WriteAudit();
        Assert.That(EngineRunParity.Inspect(playwright.ReportDirectory, playwright.NativePath,
            selenium.ReportDirectory, selenium.NativePath).Select(finding => finding.Rule),
            Is.EquivalentTo(new[] { "RUN-PARITY" }));

        seleniumCatalog["title"] = "Actual comparison";
        var amount = Row(seleniumCart[5]!, "API order total");
        amount["expected"] = "24.71";
        selenium.WriteAudit();
        Assert.That(EngineRunParity.Inspect(playwright.ReportDirectory, playwright.NativePath,
            selenium.ReportDirectory, selenium.NativePath).Select(finding => finding.Rule),
            Is.EquivalentTo(new[] { "RUN-PARITY" }));

        static JsonNode Row(JsonNode exchange, string name) =>
            exchange["comparisons"]!.AsArray().Single(row => row!["name"]!.GetValue<string>() == name)!;

        static void RecordCart(JsonNode exchange, string cartId)
        {
            var row = Row(exchange, "API order uses active cart");
            row["expected"] = cartId;
            row["actual"] = cartId;
        }
    }

    private sealed class Fixture : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("atf-native-run-").FullName;
        public string ReportDirectory => root;
        public string Html => Path.Combine(root, "extent-report.html");
        public string NativePath => Path.Combine(root, "Application.trx");
        public string RunId { get; }
        public JsonObject Audit { get; }
        public XDocument Trx { get; set; }

        public Fixture(string engine = "playwright")
        {
            RunId = engine + "-20261204-120000000-" + Guid.NewGuid().ToString("N")[..8];
            File.WriteAllText(Html, "<html><title>Application evidence fixture</title></html>");
            var htmlHash = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Html)));
            Audit = new JsonObject
            {
                ["schemaVersion"] = 1, ["engine"] = engine, ["runId"] = RunId,
                ["viewportWidth"] = 1280, ["viewportHeight"] = 800, ["htmlSha256"] = htmlHash,
                ["cases"] = new JsonArray(Methods.Select(MakeAuditCase).ToArray())
            };
            Trx = MakeNative(RunId);
            WriteAudit();
            WriteNative();
        }

        public IReadOnlyList<Finding> Inspect(string engine = "playwright") => NativeRunEvidence.Inspect(engine, root, NativePath);
        public JsonObject Case(string method) => Audit["cases"]!.AsArray().Select(node => node!.AsObject())
            .Single(candidate => candidate["method"]!.GetValue<string>() == method);
        public void WriteAudit() => File.WriteAllText(Path.Combine(root, "audit.json"), Audit.ToJsonString());
        public void WriteNative() => Trx.Save(NativePath);
        public void Dispose() => Directory.Delete(root, true);
    }

    private static JsonObject MakeAuditCase(string method)
    {
        var name = method switch
        {
            "SelectedProductKeepsItsIdentityOnTheDetailPage" => "Selected product name is preserved",
            "ConfiguredGuestCompletesOneUiOnlyFlow" => "Order confirmation and invoice · Order confirmation",
            _ => "Order confirmation"
        };
        var api = method is "ConfiguredGuestCanCompletePurchase" or "ExistingAccountCanCompletePurchase" or "NewAccountCanCompletePurchase";
        var authenticated = method is "ExistingAccountCanCompletePurchase" or "NewAccountCanCompletePurchase";
        var events = new JsonArray();
        if (authenticated)
        {
            var auth = new JsonArray();
            if (method == "NewAccountCanCompletePurchase")
                auth.Add(MakeExchange("POST", "/users/register", 201, 1, "Registration request route"));
            auth.Add(MakeExchange("POST", "/users/login", 200, 2, "API login token"));
            events.Add(MakeStep("SETUP", "Customer context", "Account heading", auth));
        }
        var body = api ? new JsonArray(
            MakeExchange("QUERY", "/products/search", 200, 3, "API search query", "API selected product belongs to search"),
            MakeExchange("GET", "/products/01M8Z5MCT98PQ94YP415RP1BXM", 200, 4, "API product id", "API product name"),
            MakeExchange("POST", "/carts/01M8Z6EX91P0PKM58F607TMDTR", 200, 5, "API cart request product", "API cart request quantity"),
            MakeExchange("GET", "/carts/01M8Z6EX91P0PKM58F607TMDTR", 200, 6, "API cart contains configured line"),
            MakeExchange("POST", "/payment/check", 200, 7, "API payment method", "API payment confirmation"),
            MakeExchange("POST", authenticated ? "/invoices" : "/invoices/guest", 201, 8,
                "API order id", "API invoice number", "UI/API invoice correlation", "API order total", "API order uses active cart"))
            : new JsonArray();
        events.Add(MakeStep("TEST BODY", "Actual comparison", name, body));
        return new JsonObject
        {
            ["method"] = method, ["testClass"] = "ShopUiTests", ["title"] = method,
            ["outcome"] = "PASS", ["events"] = events
        };
    }

    private static JsonObject MakeStep(string phase, string title, string name, JsonArray exchanges) =>
        new()
        {
            ["phase"] = phase, ["kind"] = "VALIDATION", ["title"] = title, ["target"] = "#observed",
            ["elapsedNanos"] = 100, ["failureType"] = "", ["screenshotSha256"] = "",
            ["comparisons"] = new JsonArray(MakeRow(name, "Combination Pliers", "Combination Pliers", true)),
            ["exchanges"] = exchanges
        };

    private static JsonObject MakeExchange(string method, string route, int status, int sequence, params string[] names)
    {
        var statusText = status.ToString(CultureInfo.InvariantCulture);
        var rows = new JsonArray(MakeRow("API HTTP status", status == 200 ? "200" : "HTTP 2xx", statusText, true),
            MakeRow("API response content type", "application/json", "application/json", true));
        foreach (var name in names)
            rows.Add(name == "API order total" ? MakeRow(name, "24.70", "24.70", true)
                : MakeRow(name, "Independent expected value", name == "API product name" ? "Independent expected value" : "Observed API value", true));
        return new()
        {
            ["method"] = method, ["url"] = "https://api.example.test" + route, ["status"] = status,
            ["contentType"] = "application/json", ["sequence"] = sequence, ["elapsedNanos"] = 100,
            ["requestJson"] = method == "GET" ? "" : "{\"fixture\":\"request\"}",
            ["responseJson"] = "{\"fixture\":\"response\"}", ["comparisons"] = rows
        };
    }

    private static JsonObject MakeRow(string name, string expected, string actual, bool passed) =>
        new() { ["name"] = name, ["expected"] = expected, ["actual"] = actual, ["passed"] = passed };

    private static XDocument MakeNative(string runId)
    {
        var identities = Methods.Select(name => (Name: name, Test: Guid.NewGuid(), Invocation: Guid.NewGuid())).ToArray();
        return new XDocument(new XElement(Native + "TestRun",
            new XAttribute(XNamespace.Xmlns + "native", Native.NamespaceName),
            new XElement(Native + "Results", identities.Select(item => new XElement(Native + "UnitTestResult",
                new XAttribute("testId", item.Test), new XAttribute("executionId", item.Invocation),
                new XAttribute("testName", item.Name), new XAttribute("outcome", "Passed"),
                new XElement(Native + "Output", new XElement(Native + "StdOut", "ATF_REPORT_RUN " + runId))))),
            new XElement(Native + "TestDefinitions", identities.Select(item => new XElement(Native + "UnitTest",
                new XAttribute("id", item.Test), new XElement(Native + "Execution", new XAttribute("id", item.Invocation)),
                new XElement(Native + "TestMethod", new XAttribute("className", "Atf.Shop.Checks.UI.ShopUiTests"),
                    new XAttribute("name", item.Name))))),
            new XElement(Native + "ResultSummary", new XAttribute("outcome", "Completed"),
                new XElement(Native + "Counters",
                    new[] { "total", "executed", "passed" }.Select(name => new XAttribute(name, Methods.Length)),
                    new[] { "failed", "error", "timeout", "aborted", "inconclusive", "notRunnable", "notExecuted" }.Select(name => new XAttribute(name, 0))))));
    }
}
