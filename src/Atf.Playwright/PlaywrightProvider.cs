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
            browser = await runtime.Chromium.LaunchAsync(new() { Headless = configuration.Headless, ExecutablePath = configuration.BrowserBinary });
            context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = configuration.Width, Height = configuration.Height }, Locale = "en-US" });
            var page = await context.NewPageAsync(); page.SetDefaultTimeout((float)configuration.Timeout.TotalMilliseconds); page.SetDefaultNavigationTimeout((float)configuration.Timeout.TotalMilliseconds);
            return new PlaywrightEngine(runtime, browser, context, page);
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
internal sealed class PlaywrightEngine(IPlaywright runtime, IBrowser browser, IBrowserContext context, IPage page) : IUiEngine
{
    private bool closed;
    public string Description => "Chromium " + browser.Version;
    public async Task NavigateAsync(Uri url) => _ = await page.GotoAsync(url.ToString(), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
    public Task ClickAsync(string css) => page.Locator(css).First.ClickAsync();
    public Task FillAsync(string css, string value) => page.Locator(css).First.FillAsync(value);
    public async Task<string> TextAsync(string css) { var item = page.Locator(css).First; await item.WaitForAsync(); return (await item.InnerTextAsync()).Trim(); }
    public Task<Uri> CurrentUrlAsync() => Task.FromResult(new Uri(page.Url));
    public Task<byte[]> ScreenshotAsync() => page.ScreenshotAsync(new() { FullPage = false });
    public async ValueTask DisposeAsync()
    {
        if (closed) return;
        closed = true;
        await FailurePreservation.ReleaseAsync(
            () => new ValueTask(context.CloseAsync()),
            () => new ValueTask(browser.CloseAsync()),
            () => { runtime.Dispose(); return ValueTask.CompletedTask; });
    }
}
