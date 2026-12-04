using Atf.Core;
using Atf.UI;
using Microsoft.Playwright;
namespace Atf.Playwright;

public sealed class PlaywrightProvider : IUiEngineProvider
{
    public Engine Engine => Engine.Playwright;
    public async Task<IUiEngine> OpenAsync(RunConfiguration configuration)
    {
        if (configuration.Engine != Engine) throw new ArgumentException("PlaywrightProvider requires ui.engine=playwright");
        var runtime = await Microsoft.Playwright.Playwright.CreateAsync(); IBrowser? browser = null; IBrowserContext? context = null;
        try
        {
            browser = await runtime.Chromium.LaunchAsync(new()
            {
                Headless = configuration.Headless,
                ExecutablePath = configuration.BrowserBinary,
                Timeout = (float)configuration.Timeout.TotalMilliseconds
            });
            context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = configuration.Width, Height = configuration.Height }, Locale = "en-US" });
            var page = await context.NewPageAsync(); page.SetDefaultTimeout((float)configuration.Timeout.TotalMilliseconds); page.SetDefaultNavigationTimeout((float)configuration.Timeout.TotalMilliseconds);
            return new PlaywrightEngine(runtime, browser, context, page, configuration.Timeout);
        }
        catch (Exception primary)
        {
            await FailurePreservation.SuppressReleaseAsync(primary,
                () => context == null ? ValueTask.CompletedTask : new ValueTask(context.CloseAsync()),
                () => browser == null ? ValueTask.CompletedTask : new ValueTask(browser.CloseAsync()),
                () => { runtime.Dispose(); return ValueTask.CompletedTask; });
            throw;
        }
    }
}
