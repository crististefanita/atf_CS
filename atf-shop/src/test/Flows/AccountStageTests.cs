using Atf.Core;
using Atf.Shop.Checks.Fixtures;
using Atf.Shop.Configuration;
using Atf.Shop.Flows;
using Atf.Shop.Validation;
using Atf.UI;
using static Atf.Shop.Checks.Fixtures.ShopTrafficFixture;

namespace Atf.Shop.Checks.Flows;

public sealed class AccountStageTests
{
    [Test]
    public void UnsettledUiRetainsTheOriginalLoginExchangeWithoutReplacingTheNativeCause()
    {
        var temporary = Directory.CreateTempSubdirectory("shop-account-");
        try
        {
            var file = Path.Combine(temporary.FullName, "fixture.properties");
            ShopCredentials.Synthetic().SaveNew(file);
            var fixture = new ShopFlowFixture
            {
                Rows = [Exchange("POST", "/users/login", 200,
                    "{\"email\":\"[redacted]\",\"password\":\"[redacted]\"}", "{\"access_token\":\"[redacted]\"}")]
            };
            var ui = fixture.Actions();
            var stage = new AccountStage(ui, ShopFlowFixture.Settings(file), new ShopEvidence(ui, false), ShopFlowFixture.UiOrigin);
            var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.PrepareAsync(ShopScenario.ExistingAccount))!;
            var failure = fixture.Events.Single(item => item.Title == "Account page is displayed");
            var verification = fixture.Events.Single(item => item.Title == "Customer session did not become ready");
            var login = verification.Exchanges.Single();
            Assert.That(primary.Message, Does.Contain("Account page is displayed"), "Keep the account readiness failure");
            Assert.That(failure.Kind, Is.EqualTo(AuditKind.FAILURE), "Publish a failed readiness observation");
            Assert.That(failure.Failure, Is.SameAs(primary), "Keep the original readiness cause");
            Assert.That(fixture.Clicks, Is.EqualTo(1), "Submit credentials once");
            Assert.That(login.Exchange, Is.SameAs(fixture.Rows[0]), "Retain the accepted login in the failure checkpoint");
            Assert.That(login.Passed, Is.True, "Preserve the accepted API verdict");
            Assert.That(verification.Comparisons.Single(), Is.EqualTo(new Comparison("Account heading", "My account", "Login", false)),
                "Explain the unresolved account heading");
            Assert.That(primary.Data["Atf.Suppressed"], Is.EqualTo(new[] { verification.Failure }), "Keep the diagnostic failure secondary");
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
            var accepted = Exchange("POST", "/users/login", 200, "{}", "{\"access_token\":\"[redacted]\"}");
            var fixture = new ShopFlowFixture { Rows = [accepted], AccountHeadings = ["", "Sign in", "My account", ""] };
            var ui = fixture.Actions(TimeSpan.FromSeconds(2));
            await new AccountStage(ui, ShopFlowFixture.Settings(file), new ShopEvidence(ui, false), ShopFlowFixture.UiOrigin).PrepareAsync(ShopScenario.ExistingAccount);
            var proof = fixture.Events.Single(item => item.Title == "Customer session is confirmed");
            Assert.That(proof.Comparisons.Single(), Is.EqualTo(new Comparison("Account heading", "My account", "My account", true)),
                "Publish the bounded settled snapshot");
            Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(accepted), "Link the original login exchange");
            Assert.That(proof.Exchanges.Single().Passed, Is.True, "Retain the accepted status and token proof");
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
            var rejected = Exchange("POST", "/users/login", 401, "{}", "{}");
            var fixture = new ShopFlowFixture { Rows = [rejected], AccountHeadings = [""] };
            var ui = fixture.Actions();
            var stage = new AccountStage(ui, ShopFlowFixture.Settings(file), new ShopEvidence(ui, false), ShopFlowFixture.UiOrigin);
            var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.PrepareAsync(ShopScenario.ExistingAccount))!;
            var proof = fixture.Events.Single(item => item.Title == "Customer sign-in is rejected");
            var login = proof.Exchanges.Single();
            var status = login.Comparisons.Single(row => row.Name == "API HTTP status");
            Assert.That(primary.Message, Does.Contain("Original login request returned HTTP 401"), "Keep HTTP 401 as the primary reason");
            Assert.That(login.Exchange, Is.SameAs(rejected), "Bind the failed comparison to the original login");
            Assert.That(status, Is.EqualTo(new Comparison("API HTTP status", "200", "401", false)),
                "Compare the expected and observed login statuses");
            Assert.That(proof.Comparisons.Single(), Is.EqualTo(new Comparison("Account heading", "My account", "", false)),
                "Record the heading seen when login was rejected");
            Assert.That(fixture.AccountHeadingReads, Is.EqualTo(1), "Record one rejected-state snapshot without waiting for a session");
            Assert.That(fixture.Clicks, Is.EqualTo(1), "Submit credentials once");
            Assert.That(primary.Data["Atf.Suppressed"], Is.EqualTo(new[] { proof.Failure }), "Keep the audit rejection secondary");
        }
        finally { temporary.Delete(recursive: true); }
    }
}
