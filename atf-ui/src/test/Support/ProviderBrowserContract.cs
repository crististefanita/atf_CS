using System.Text;
using Atf.Core;

namespace Atf.UI.Checks.Support;

internal static class ProviderBrowserContract
{
    private static readonly Uri Page = new("data:text/html;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes("""
        <!doctype html>
        <html lang="en">
        <meta charset="utf-8">
        <title>Provider controls</title>
        <style>input, select, button { display: block; margin: 4px; }</style>
        <input id="first-text" class="text-field" value="first">
        <input id="second-text" class="text-field" value="second">
        <input id="date" type="date" value="2024-01-02">
        <input id="locked-text" readonly value="locked">
        <button data-unlock="locked-text">Unlock text</button>
        <input id="locked-date" type="date" readonly value="2024-01-02">
        <button data-unlock="locked-date">Unlock date</button>
        <select id="first-select" class="choice"><option value="initial-first">Initial</option><option value="chosen-first">Select by label</option></select>
        <select id="second-select" class="choice"><option value="initial-second">Initial</option><option value="chosen-second">Select by label</option></select>
        <span class="observation" hidden>first observation</span>
        <span class="observation">second observation</span>
        <button id="native-action">Apply action</button>
        <div id="status">waiting</div>
        <div id="events"></div>
        <script>
        const events = document.getElementById('events');
        for (const input of document.querySelectorAll('input')) {
            for (const type of ['input', 'change']) {
                input.addEventListener(type, () => { events.textContent += input.id + ':' + type + ';'; });
            }
        }
        for (const button of document.querySelectorAll('[data-unlock]')) {
            button.addEventListener('click', () => { document.getElementById(button.dataset.unlock).readOnly = false; });
        }
        document.getElementById('native-action').addEventListener('click', () => {
            document.getElementById('status').textContent = 'clicked';
        });
        </script>
        </html>
        """)));

    public static async Task VerifyAsync(IUiEngineProvider provider, Type readOnlyTimeout)
    {
        var configuration = new RunConfiguration(RunConfiguration.FindRoot(), provider.Engine, true,
            TimeSpan.FromSeconds(15), 900, 700, new Uri("https://component.invalid"),
            Environment.GetEnvironmentVariable("ATF_UI_BROWSER_BINARY"),
            provider.Engine == Engine.Selenium ? Environment.GetEnvironmentVariable("ATF_UI_DRIVER_BINARY") : null,
            "artifacts/test-results");

        await using var engine = await provider.OpenAsync(configuration);
        await engine.NavigateAsync(Page);
        Assert.That(await engine.CurrentUrlAsync(), Is.EqualTo(Page), "Navigation must retain the local fixture URL.");
        Assert.That(engine.Description, Is.Not.Empty, "The provider must describe the real browser.");
        Assert.That(await engine.TextAsync("#status"), Is.EqualTo("waiting"));
        await engine.ClickAsync("#native-action");
        Assert.That(await engine.TextAsync("#status"), Is.EqualTo("clicked"));

        await engine.FillAsync(".text-field", "changed");
        await AssertInputAsync(engine, "first-text", "changed");
        Assert.That((await engine.ObserveAsync("#second-text")).Value, Is.EqualTo("second"),
            "Filling a repeated selector must leave the later match unchanged.");
        await engine.FillAsync("#date", "2031-02-03");
        await AssertInputAsync(engine, "date", "2031-02-03");

        await VerifyReadOnlyRepairAsync(engine, "locked-text", "replacement", readOnlyTimeout);
        await VerifyReadOnlyRepairAsync(engine, "locked-date", "2031-02-03", readOnlyTimeout);

        await engine.SelectAsync(".choice", "Select by label");
        var selected = await engine.ObserveAsync("#first-select");
        Assert.That(selected.SelectedText, Is.EqualTo("Select by label"));
        Assert.That(selected.Value, Is.EqualTo("chosen-first"));
        Assert.That((await engine.ObserveAsync("#second-select")).Value, Is.EqualTo("initial-second"),
            "Selecting by label must leave the later match unchanged.");

        var first = await engine.ObserveAsync(".observation");
        Assert.That(first.Count, Is.EqualTo(2));
        Assert.That(first.Text, Is.EqualTo("first observation"));
        Assert.That(first.Visible, Is.False, "A later visible match must not replace the first observation.");
        Assert.That(await engine.ObserveAsync("#absent"), Is.EqualTo(ElementState.Absent));

        var screenshot = await engine.ScreenshotAsync();
        Assert.That(screenshot.Take(8), Is.EqualTo(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            "The live provider must return PNG evidence.");
    }

    private static async Task VerifyReadOnlyRepairAsync(IUiEngine engine, string id, string replacement, Type readOnlyTimeout)
    {
        var selector = "#" + id;
        var original = (await engine.ObserveAsync(selector)).Value;
        var originalEvents = await engine.TextAsync("#events");
        Assert.ThrowsAsync(readOnlyTimeout, () => engine.FillAsync(selector, replacement),
            $"A fill must reject the read-only input {id} through the action timeout.");
        Assert.That((await engine.ObserveAsync(selector)).Value, Is.EqualTo(original));
        Assert.That(await engine.TextAsync("#events"), Is.EqualTo(originalEvents),
            $"Refusing {id} must not dispatch input or change events.");

        await engine.ClickAsync($"[data-unlock='{id}']");
        await engine.FillAsync(selector, replacement);
        await AssertInputAsync(engine, id, replacement);
    }

    private static async Task AssertInputAsync(IUiEngine engine, string id, string expected)
    {
        Assert.That((await engine.ObserveAsync("#" + id)).Value, Is.EqualTo(expected));
        Assert.That(await engine.TextAsync("#events"), Does.Contain(id + ":input;"));
    }
}
