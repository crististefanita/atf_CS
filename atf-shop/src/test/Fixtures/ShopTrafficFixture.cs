using Atf.Core;

namespace Atf.Shop.Checks.Fixtures;

internal static class ShopTrafficFixture
{
    public static NetworkExchange Exchange(string method, string target, int status, string request, string response) =>
        new(1, method, new Uri("https://api.example.invalid" + target), status, request, response, "application/json", 100);
}
