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
            var accepted = Exchange("POST", "/users/login", 200, "{}", "{\"access_token\":\"[redacted]\"}");
            var fixture = new ShopFlowFixture { Rows = [accepted], AccountHeadings = ["", "Sign in", "My account", ""] };
            var ui = fixture.Actions(TimeSpan.FromSeconds(2));
            await new AccountStage(ui, ShopFlowFixture.Settings(file), new ShopEvidence(ui, false), ShopFlowFixture.UiOrigin).PrepareAsync(ShopScenario.ExistingAccount);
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
            var rejected = Exchange("POST", "/users/login", 401, "{}", "{}");
            var fixture = new ShopFlowFixture { Rows = [rejected], AccountHeadings = [""] };
            var ui = fixture.Actions();
            var stage = new AccountStage(ui, ShopFlowFixture.Settings(file), new ShopEvidence(ui, false), ShopFlowFixture.UiOrigin);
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
}
