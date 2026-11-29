using Atf.Core;
using Atf.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
namespace Atf.Selenium;

public sealed class SeleniumProvider : IUiEngineProvider
{
    public Engine Engine => Engine.Selenium;
    public async Task<IUiEngine> OpenAsync(RunConfiguration configuration)
    {
        if (configuration.Engine != Engine) throw new ArgumentException("SeleniumProvider requires ui.engine=selenium");
        var options = new ChromeOptions(); if (configuration.Headless) options.AddArgument("--headless=new");
        if (configuration.BrowserBinary != null) options.BinaryLocation = configuration.BrowserBinary;
        options.AddArguments("--lang=en-US", "--force-device-scale-factor=1", "--window-size=" + configuration.Width + "," + configuration.Height);
        var service = configuration.DriverBinary == null ? ChromeDriverService.CreateDefaultService() : ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(configuration.DriverBinary), Path.GetFileName(configuration.DriverBinary)); service.HideCommandPromptWindow = true;
        ChromeDriver? driver = null;
        try
        {
            driver = new ChromeDriver(service, options, configuration.Timeout); driver.Manage().Timeouts().PageLoad = configuration.Timeout; driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero; driver.Manage().Timeouts().AsynchronousJavaScript = configuration.Timeout;
            driver.Manage().Window.Size = new(configuration.Width, configuration.Height);
            var outer = driver.Manage().Window.Size; var innerWidth = Convert.ToInt32(driver.ExecuteScript("return window.innerWidth")); var innerHeight = Convert.ToInt32(driver.ExecuteScript("return window.innerHeight"));
            driver.Manage().Window.Size = new(outer.Width + configuration.Width - innerWidth, outer.Height + configuration.Height - innerHeight);
            return new SeleniumEngine(driver, service, configuration.Timeout);
        }
        catch (Exception primary)
        {
            await FailurePreservation.SuppressReleaseAsync(primary,
                () => { driver?.Quit(); return ValueTask.CompletedTask; },
                () => { service.Dispose(); return ValueTask.CompletedTask; });
            throw;
        }
    }
}
internal sealed class SeleniumEngine(IWebDriver driver, IDisposable service, TimeSpan timeout) : IUiEngine
{
    private bool closed;
    private IWebElement Visible(string css, bool clickable = false)
    {
        var wait = new WebDriverWait(driver, timeout);
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
        return wait.Until(d => { var item = d.FindElements(By.CssSelector(css)).FirstOrDefault(); return item?.Displayed == true && (!clickable || item.Enabled) ? item : null; })!;
    }
    public string Description => "Chrome " + ((IHasCapabilities)driver).Capabilities.GetCapability("browserVersion");
    public Task NavigateAsync(Uri url) { driver.Navigate().GoToUrl(url); return Task.CompletedTask; }
    public Task ClickAsync(string css) { Visible(css, true).Click(); return Task.CompletedTask; }
    public Task FillAsync(string css, string value) { var item = Visible(css); item.Clear(); item.SendKeys(value); return Task.CompletedTask; }
    public Task<string> TextAsync(string css) => Task.FromResult(Visible(css).Text.Trim());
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
