using System.Text.Json;
using Atf.Api;
using Atf.Core;
using Atf.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
namespace Atf.Selenium;

internal sealed class SeleniumEngine(IWebDriver driver, IDisposable service, TimeSpan timeout) : IUiEngine
{
    private bool closed;
    private SeleniumTraffic? traffic;

    private IWebElement Visible(string selector, Func<IWebElement, bool>? eligible = null)
    {
        var wait = new WebDriverWait(driver, timeout);
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
        var by = selector.StartsWith("xpath=", StringComparison.Ordinal) ? By.XPath(selector[6..]) : By.CssSelector(selector);
        return wait.Until(d =>
        {
            var item = d.FindElements(by).FirstOrDefault();
            return item?.Displayed == true && (eligible is null || eligible(item)) ? item : null;
        })!;
    }

    public string Description => "Chrome " + ((IHasCapabilities)driver).Capabilities.GetCapability("browserVersion");
    public Task NavigateAsync(Uri url) { driver.Navigate().GoToUrl(url); return Task.CompletedTask; }
    public Task ClickAsync(string css) { Visible(css, item => item.Enabled).Click(); return Task.CompletedTask; }

    public Task FillAsync(string css, string value)
    {
        var input = Visible(css, item => item.Enabled &&
            !string.Equals(item.GetDomProperty("readOnly"), "true", StringComparison.OrdinalIgnoreCase));
        if (input.GetDomAttribute("type") == "date")
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("""
                if (arguments[0].matches(':disabled') || arguments[0].readOnly) throw new Error('Input is not editable');
                Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set.call(arguments[0], arguments[1]);
                arguments[0].dispatchEvent(new Event('input', { bubbles: true }));
                arguments[0].dispatchEvent(new Event('change', { bubbles: true }));
                """, input, value);
        }
        else
        {
            input.Clear();
            input.SendKeys(value);
        }
        return Task.CompletedTask;
    }

    public Task<string> TextAsync(string css) => Task.FromResult(Visible(css).Text.Trim());
    public Task SelectAsync(string selector, string label)
    {
        new SelectElement(Visible(selector, item => item.Enabled)).SelectByText(label);
        return Task.CompletedTask;
    }

    public Task<ElementState> ObserveAsync(string selector)
    {
        var result = ((IJavaScriptExecutor)driver).ExecuteScript("return (" + DomSnapshot.Script + ")(arguments[0]);", selector);
        return Task.FromResult(DomSnapshot.Read(JsonSerializer.SerializeToElement(result)));
    }

    public Task CaptureTrafficAsync(Uri origin)
    {
        if (traffic is not null) throw new InvalidOperationException("Traffic capture is already active.");
        if (driver is not ChromeDriver chrome) throw new NotSupportedException("Traffic capture requires an owned Chrome driver.");
        traffic = new SeleniumTraffic(origin, chrome.ExecuteCdpCommand,
            () => chrome.Manage().Logs.GetLog(LogType.Performance).Select(entry => entry.Message).ToArray());
        return Task.CompletedTask;
    }

    public Task<long> TrafficMarkerAsync() => Traffic.MarkerAsync();
    public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => Traffic.SinceAsync(marker);
    public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        Task.FromResult(Traffic.DiagnosticsSince(marker));

    private SeleniumTraffic Traffic => traffic ?? throw new InvalidOperationException("Traffic capture is not active.");

    public Task<Uri> CurrentUrlAsync() => Task.FromResult(new Uri(driver.Url));
    public Task<byte[]> ScreenshotAsync() => Task.FromResult(((ITakesScreenshot)driver).GetScreenshot().AsByteArray);
    public async ValueTask DisposeAsync()
    {
        if (closed) return;
        closed = true;
        await FailurePreservation.ReleaseAsync(
            () => { driver.Quit(); return ValueTask.CompletedTask; },
            () => { service.Dispose(); return ValueTask.CompletedTask; });
    }
}
