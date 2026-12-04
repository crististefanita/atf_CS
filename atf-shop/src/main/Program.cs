using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Services;

namespace Atf.Shop;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args is not ["--prepare-fixture"])
        {
            Console.Error.WriteLine("Usage: dotnet run --project atf-shop/src/main -- --prepare-fixture");
            return 2;
        }

        await ShopFixtureBootstrap.PrepareAsync(ShopSettings.Load(RunConfiguration.FindRoot()));
        return 0;
    }
}
