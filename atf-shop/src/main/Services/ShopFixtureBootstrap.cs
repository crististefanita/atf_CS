using Atf.Api;
using Atf.Shop.Configuration;
using System.Text.Json.Nodes;

namespace Atf.Shop.Services;

/// <summary>Opt-in preparation of the synthetic existing-account fixture.</summary>
internal static class ShopFixtureBootstrap
{
    public static async Task PrepareAsync(ShopSettings settings)
    {
        using var client = new ApiClient(settings.Api, TimeSpan.FromSeconds(30));
        if (File.Exists(settings.AccountFile))
        {
            await VerifyAsync(client, ShopCredentials.Load(settings.AccountFile));
            Console.WriteLine("Existing synthetic Shop fixture verified.");
            return;
        }
        var account = ShopCredentials.Synthetic();
        var registration = new JsonObject
        {
            ["first_name"] = account.FirstName, ["last_name"] = account.LastName,
            ["email"] = account.Email, ["password"] = account.Password, ["dob"] = "1990-01-15", ["phone"] = "2025550108",
            ["address"] = new JsonObject
            {
                ["street"] = settings.Billing.Street, ["city"] = settings.Billing.City, ["state"] = settings.Billing.State,
                ["country"] = "US", ["postal_code"] = settings.Billing.PostalCode
            }
        };
        var response = await client.PostAsync("/users/register", registration);
        if (response.Status is < 200 or >= 300)
            throw new InvalidOperationException($"Fixture registration returned HTTP {response.Status}. Inspect the demo before trying again.");
        account.SaveNew(settings.AccountFile);
        await VerifyAsync(client, account);
        Console.WriteLine("Synthetic Shop fixture created in its ignored project-local file.");
    }

    private static async Task VerifyAsync(ApiClient client, ShopCredentials account)
    {
        var response = await client.PostAsync("/users/login", new JsonObject { ["email"] = account.Email, ["password"] = account.Password });
        var token = (response.Body as JsonObject)?["access_token"] as JsonValue;
        if (response.Status != 200 || token == null || !token.TryGetValue<string>(out var value) || string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Fixture login returned HTTP {response.Status}. Preserve the fixture before preparing a replacement.");
    }
}
