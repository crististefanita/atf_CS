using Atf.Api;
using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Flows;
using Atf.Shop.Services;
using Atf.Shop.Validation;
using Atf.UI;

namespace Atf.Shop.Checks;

public sealed class ShopFlowTests
{
    [Test]
    public async Task SuccessfulApiWaitDoesNotQueryOrPublishUnrelatedDiagnostics()
    {
        var fixture = new Fixture { Rows = [ShopValidationTests.Exchange("POST", "/invoices", 201, "{}", "{}")] };
        var exchange = await new ShopBrowserApi(fixture.Actions(), true)
            .SingleMutationAsync(0, row => ShopBrowserApi.Route(row, "POST", "/invoices"), "order");
        Assert.That(exchange, Is.SameAs(fixture.Rows[0]));
        Assert.That(fixture.DiagnosticQueries, Is.Zero);
        Assert.That(fixture.Events, Is.Empty);
    }

    [Test]
    public void UiOnlyFailedWaitNeverQueriesCaptureDiagnostics()
    {
        var fixture = new Fixture();
        Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new ShopBrowserApi(fixture.Actions(), false).AwaitAsync(0, _ => false, "UI-only settlement"));
        Assert.That(fixture.DiagnosticQueries, Is.Zero);
        Assert.That(fixture.Events.Single().Kind, Is.EqualTo(AuditKind.FAILURE));
    }

    [Test]
    public void FailedApiWaitKeepsItsPrimaryFailureAndAddsOnlySafeSourceCodes()
    {
        var fixture = new Fixture();
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new ShopBrowserApi(fixture.Actions(), true).AwaitAsync(0, _ => false, "invoice"))!;
        Assert.That(primary, Is.SameAs(fixture.Events.Single().Failure));
        Assert.That(fixture.DiagnosticQueries, Is.EqualTo(1));
        var diagnostic = ((List<Exception>)primary.Data["Atf.Suppressed"]!).Single();
        Assert.That(diagnostic.Message, Does.Contain("POST/network-loading-failed").And.Not.Contain("https://"));
    }

    [Test]
    public void DiagnosticLookupFailureCannotMaskTheWaitOrExposeProtocolDetails()
    {
        var fixture = new Fixture { DiagnosticFailure = true };
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new ShopBrowserApi(fixture.Actions(), true).AwaitAsync(0, _ => false, "invoice"))!;
        Assert.That(primary, Is.SameAs(fixture.Events.Single().Failure));
        var diagnostic = ((List<Exception>)primary.Data["Atf.Suppressed"]!).Single();
        Assert.That(diagnostic.Message, Is.EqualTo("Passive capture source diagnostics unavailable."));
        Assert.That(diagnostic.InnerException, Is.Null);
        Assert.That(diagnostic.ToString(), Does.Not.Contain("private"));
    }

    [Test]
    public void RejectedOrderKeepsTheOriginalExchangeWithoutReplayingConfirmation()
    {
        var rejected = ShopValidationTests.Exchange("POST", "/invoices/guest", 409,
            "{\"cart_id\":\"cart-a\"}", "{\"message\":\"The demo could not create the invoice\"}");
        var fixture = new Fixture { Rows = [rejected] };
        var ui = fixture.Actions();
        var order = new OrderExpectation(12.35m, 2);
        var stage = new CheckoutStage(ui, Settings("fixture.properties"), new ShopEvidence(ui, false),
            ScenarioPolicy.For(ShopScenario.GuestApi), new CatalogStage.PreparedProduct("product-a", order, 0));
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.OrderAsync("cart-a"))!;
        Assert.That(primary.Message, Does.Contain("Original order request returned HTTP 409"));
        Assert.That(fixture.Clicks, Is.EqualTo(1));
        var proof = fixture.Events.Single(item => item.Title == "Order attempt did not settle");
        Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(rejected));
        Assert.That(proof.Exchanges.Single().Comparisons.Any(row => row.Name == "API HTTP status" && !row.Passed), Is.True);
    }

    [Test]
    public async Task PreparingTwiceCannotRepeatBrowserTrafficSetup()
    {
        var fixture = new Fixture();
        var journey = new ShopJourney(fixture.Actions(), Fixture.UiOrigin, Settings("fixture.properties"));
        await journey.PrepareAsync(ShopScenario.GuestApi);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await journey.PrepareAsync(ShopScenario.GuestApi));
        Assert.That(fixture.CaptureCalls, Is.EqualTo(1));
        Assert.That(fixture.Clicks, Is.Zero);
    }

    [Test]
    public async Task PreparedScenarioCannotBeReplacedBeforePurchaseActions()
    {
        var fixture = new Fixture();
        var journey = new ShopJourney(fixture.Actions(), Fixture.UiOrigin, Settings("fixture.properties"));
        await journey.PrepareAsync(ShopScenario.GuestApi);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await journey.PurchaseAsync(ShopScenario.GuestUi));
        Assert.That(fixture.CaptureCalls, Is.EqualTo(1));
        Assert.That(fixture.Clicks, Is.Zero);
    }

    [Test]
    public void UnsettledUiRetainsTheOriginalLoginExchangeWithoutReplacingTheNativeCause()
    {
        var temporary = Directory.CreateTempSubdirectory("shop-account-");
        try
        {
            var file = Path.Combine(temporary.FullName, "fixture.properties");
            ShopCredentials.Synthetic().SaveNew(file);
            var fixture = new Fixture
            {
                Rows = [ShopValidationTests.Exchange("POST", "/users/login", 200,
                    "{\"email\":\"[redacted]\",\"password\":\"[redacted]\"}", "{\"access_token\":\"[redacted]\"}")]
            };
            var ui = fixture.Actions();
            var stage = new AccountStage(ui, Settings(file), new ShopEvidence(ui, false), Fixture.UiOrigin);
            var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.PrepareAsync(ShopScenario.ExistingAccount))!;
            var verification = fixture.Events.Single(item => item.Title == "Customer session did not become ready");
            Assert.That(primary.Message, Does.Contain("Account page is displayed"));
            Assert.That(fixture.Clicks, Is.EqualTo(1));
            Assert.That(verification.Exchanges.Single().Exchange, Is.SameAs(fixture.Rows[0]));
            Assert.That(verification.Exchanges.Single().Passed, Is.True);
            Assert.That(verification.Comparisons.Single().Actual, Is.EqualTo("Login"));
            Assert.That(verification.Comparisons.Single().Passed, Is.False);
            Assert.That(((List<Exception>)primary.Data["Atf.Suppressed"]!).Count, Is.EqualTo(1));
        }
        finally { temporary.Delete(recursive: true); }
    }

    [Test]
    public async Task SettledAccountHeadingStaysBoundToTheOriginalLoginExchange()
    {
        var temporary = Directory.CreateTempSubdirectory("shop-account-ready-");
        try
        {
            var file = Path.Combine(temporary.FullName, "fixture.properties");
            ShopCredentials.Synthetic().SaveNew(file);
            var accepted = ShopValidationTests.Exchange("POST", "/users/login", 200, "{}", "{\"access_token\":\"[redacted]\"}");
            var fixture = new Fixture { Rows = [accepted], AccountHeadings = ["", "Sign in", "My account", ""] };
            var ui = fixture.Actions(TimeSpan.FromSeconds(2));
            await new AccountStage(ui, Settings(file), new ShopEvidence(ui, false), Fixture.UiOrigin).PrepareAsync(ShopScenario.ExistingAccount);
            var proof = fixture.Events.Single(item => item.Title == "Customer session is confirmed");
            Assert.That(proof.Comparisons.Single().Actual, Is.EqualTo("My account"));
            Assert.That(proof.Comparisons.Single().Passed, Is.True);
            Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(accepted));
            Assert.That(fixture.AccountHeadingReads, Is.EqualTo(3), "Publish the bounded settled snapshot without rereading the heading.");
            Assert.That(fixture.Clicks, Is.EqualTo(1));
        }
        finally { temporary.Delete(recursive: true); }
    }

    [Test]
    public void RejectedLoginReportsItsHttpStatusAndDoesNotReplayCredentials()
    {
        var temporary = Directory.CreateTempSubdirectory("shop-account-rejected-");
        try
        {
            var file = Path.Combine(temporary.FullName, "fixture.properties");
            ShopCredentials.Synthetic().SaveNew(file);
            var rejected = ShopValidationTests.Exchange("POST", "/users/login", 401, "{}", "{}");
            var fixture = new Fixture { Rows = [rejected], AccountHeadings = [""] };
            var ui = fixture.Actions();
            var stage = new AccountStage(ui, Settings(file), new ShopEvidence(ui, false), Fixture.UiOrigin);
            var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.PrepareAsync(ShopScenario.ExistingAccount))!;
            var proof = fixture.Events.Single(item => item.Title == "Customer sign-in is rejected");
            Assert.That(primary.Message, Does.Contain("Original login request returned HTTP 401"));
            Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(rejected));
            Assert.That(proof.Comparisons.Single().Passed, Is.False);
            Assert.That(fixture.AccountHeadingReads, Is.EqualTo(1), "Record one rejected-state snapshot without waiting for a session.");
            Assert.That(fixture.Clicks, Is.EqualTo(1));
        }
        finally { temporary.Delete(recursive: true); }
    }

    private static ShopSettings Settings(string account) => new(new Uri("https://api.example.invalid"), "Pliers", 2,
        "Cash on Delivery", new Guest("fixture@example.test", "Fixture", "Customer"),
        new Billing("United States", "90210", "1", "Fixture Street", "Fixture City", "CA"), account);

    private sealed class Fixture : IUiEngine, IUiAuditSink
    {
        public static Uri UiOrigin { get; } = new("https://ui.example.invalid");
        public string Description => "Component port";
        public List<UiAuditEvent> Events { get; } = [];
        public IReadOnlyList<NetworkExchange> Rows { get; init; } = [];
        public IReadOnlyList<string> AccountHeadings { get; init; } = ["Login"];
        public bool DiagnosticFailure { get; init; }
        public int DiagnosticQueries { get; private set; }
        public int CaptureCalls { get; private set; }
        public int Clicks { get; private set; }
        public int AccountHeadingReads { get; private set; }

        public UiActions Actions(TimeSpan? timeout = null) => new(this, this, timeout ?? TimeSpan.FromMilliseconds(20));
        public Task NavigateAsync(Uri url) => Task.CompletedTask;
        public Task ClickAsync(string selector) { Clicks++; return Task.CompletedTask; }
        public Task FillAsync(string selector, string value) => Task.CompletedTask;
        public Task<string> TextAsync(string selector) => Task.FromResult("Login");
        public Task<Uri> CurrentUrlAsync() => Task.FromResult(new Uri(UiOrigin, "/auth/login"));
        public Task<byte[]> ScreenshotAsync() => Task.FromResult<byte[]>([]);
        public Task<ElementState> ObserveAsync(string selector)
        {
            var text = selector == "h1" ? AccountHeadings[Math.Min(AccountHeadingReads++, AccountHeadings.Count - 1)] : "";
            return Task.FromResult(new ElementState(text, "", "", "", "block", "visible", true, true, 1, 100, 20));
        }
        public Task CaptureTrafficAsync(Uri origin) { CaptureCalls++; return Task.CompletedTask; }
        public Task<long> TrafficMarkerAsync() => Task.FromResult(0L);
        public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => Task.FromResult(Rows);
        public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker)
        {
            DiagnosticQueries++;
            if (DiagnosticFailure) throw new InvalidOperationException("private token and https://private.invalid");
            return Task.FromResult<IReadOnlyList<TrafficJournal.Diagnostic>>([new(1, "POST", "network-loading-failed")]);
        }

        public Task AcceptAsync(UiAuditEvent observation) { Events.Add(observation); return Task.CompletedTask; }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
