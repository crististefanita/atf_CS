using Atf.Core;
using Atf.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Atf.Selenium;

public sealed class SeleniumProvider : IUiEngineProvider
{
    public Engine Engine => Engine.Selenium;

    public async Task<IUiEngine> OpenAsync(RunConfiguration configuration)
    {
        if (configuration.Engine != Engine) throw new ArgumentException("SeleniumProvider requires ui.engine=selenium");
        var options = new ChromeOptions();
        options.SetLoggingPreference(LogType.Performance, LogLevel.All);
        if (configuration.Headless) options.AddArgument("--headless=new");
        if (configuration.BrowserBinary != null) options.BinaryLocation = configuration.BrowserBinary;
        options.AddArguments("--lang=en-US", "--force-device-scale-factor=1", "--window-size=" + configuration.Width + "," + configuration.Height);
        var service = configuration.DriverBinary is null
            ? ChromeDriverService.CreateDefaultService()
            : ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(configuration.DriverBinary),
                Path.GetFileName(configuration.DriverBinary));
        service.HideCommandPromptWindow = true;
        service.InitializationTimeout = configuration.Timeout;
        ChromeDriver? driver = null;
        try
        {
            driver = new ChromeDriver(service, options, CommandTimeout(configuration.Timeout));
            var timeouts = driver.Manage().Timeouts();
            timeouts.PageLoad = configuration.Timeout;
            timeouts.ImplicitWait = TimeSpan.Zero;
            timeouts.AsynchronousJavaScript = configuration.Timeout;
            var window = driver.Manage().Window;
            window.Size = new(configuration.Width, configuration.Height);
            var outer = window.Size;
            var innerWidth = Convert.ToInt32(driver.ExecuteScript("return window.innerWidth"));
            var innerHeight = Convert.ToInt32(driver.ExecuteScript("return window.innerHeight"));
            window.Size = new(outer.Width + configuration.Width - innerWidth, outer.Height + configuration.Height - innerHeight);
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

    internal static TimeSpan CommandTimeout(TimeSpan browserTimeout)
    {
        // Match Java's default WebDriver read budget and leave time for ChromeDriver to return its timeout.
        var standardReadBudget = TimeSpan.FromMinutes(3);
        var browserResponseBudget = browserTimeout + TimeSpan.FromSeconds(5);
        return standardReadBudget > browserResponseBudget ? standardReadBudget : browserResponseBudget;
    }
}
