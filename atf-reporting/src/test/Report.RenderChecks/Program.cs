using Microsoft.Playwright;
using Atf.Governance;
using Atf.Governance.Evidence;
using System.Security.Cryptography;
using System.Text.Json;

if (args.Length != 2) { Console.Error.WriteLine("Usage: Report.RenderChecks <extent-report.html> <evidence-directory>"); return 2; }
var input = Path.GetFullPath(args[0]);
var output = Path.GetFullPath(args[1]);
if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any()) { Console.Error.WriteLine("REPORT-EVIDENCE: Repair hint: use a new or empty evidence directory; preserve earlier results"); return 2; }
Directory.CreateDirectory(output);
var findings = new List<string>();
var metrics = new List<JsonElement>();
var externalRequests = new List<string>();
var pageErrors = new List<string>();
JsonElement comparisons = JsonSerializer.SerializeToElement(Array.Empty<object>()), actions = comparisons;
int distinctViewportPngs = 0;
void Require(bool accepted, string rule, string hint) { if (!accepted) throw new InvalidOperationException(rule + ": Repair hint: " + hint); }
try
{
    Require(Path.GetFileName(input) == "extent-report.html", "REPORT-NAME", "publish an explicit extent-report.html filename");
    using var runtime = await Playwright.CreateAsync();
    var binary = Environment.GetEnvironmentVariable("ATF_UI_BROWSER_BINARY")?.Trim();
    await using var browser = await runtime.Chromium.LaunchAsync(new() { Headless = true, ExecutablePath = string.IsNullOrEmpty(binary) ? null : Path.GetFullPath(binary) });
    foreach (var width in new[] { 1440, 1100 })
    {
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = 900 } });
        await context.RouteAsync("**/*", async route =>
        {
            if (route.Request.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) { externalRequests.Add(route.Request.Url); await route.AbortAsync(); }
            else await route.ContinueAsync();
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(10000);
        page.PageError += (_, error) => pageErrors.Add(error);
        await page.GotoAsync(new Uri(input).AbsoluteUri);
        await page.Locator("#nav-overview").ClickAsync();
        await page.Keyboard.PressAsync("Control+Home");
        await page.ScreenshotAsync(new() { Path = Path.Combine(output, width + "-overview.png") });
        await page.Locator("#nav-test").ClickAsync();
        await page.Locator("#test-view .test-list-item").First.ClickAsync();
        var detail = page.Locator("#test-view .test-content-detail");
        var actionOwners = detail.Locator("details.atf-ui-action-sequence");
        Require(await actionOwners.CountAsync() == 2, "REPORT-OWNER", "retain two owned action groups for the existing catalog scenario");
        foreach (var owner in await actionOwners.AllAsync()) Require(!await owner.EvaluateAsync<bool>("e=>e.open"), "REPORT-DISCLOSURE", "keep action mechanics collapsed before explicit expansion");
        await page.Locator("#test-view [title='Expand all nodes']:visible").ClickAsync();
        await page.ScreenshotAsync(new() { Path = Path.Combine(output, width + "-hierarchy.png") });
        var tables = detail.Locator("table.helm-validation-table");
        Require(await tables.CountAsync() == 4, "REPORT-COMPARISON", "retain the four existing application comparisons");
        for (int depth = 0; depth < 6; depth++)
        {
            var closed = detail.Locator("details:not([open]) > summary:visible");
            if (await closed.CountAsync() == 0) break;
            foreach (var summary in await closed.AllAsync()) if (await summary.IsVisibleAsync()) await summary.ClickAsync();
        }
        comparisons = await detail.Locator("table.helm-validation-table tbody > tr").EvaluateAllAsync<JsonElement>("rows=>rows.map(row=>Array.from(row.cells,c=>c.innerText.trim()))");
        var expected = new[] { "Catalog product has a name", "Product detail route", "Selected product name is preserved", "Product detail offers its purchase action" };
        Require(comparisons.GetArrayLength() == 4, "REPORT-COMPARISON", "bind every comparison to an expected and actual value");
        for (int index = 0; index < 4; index++)
        {
            var row = comparisons[index];
            Require(row.GetArrayLength() == 4 && row[0].GetString() == expected[index] && row[3].GetString() == "✅" && !string.IsNullOrWhiteSpace(row[1].GetString()) && !string.IsNullOrWhiteSpace(row[2].GetString()), "REPORT-COMPARISON", "restore the source-owned name, expected value, observation and passing verdict");
            await tables.Nth(index).ScrollIntoViewIfNeededAsync();
            await page.ScreenshotAsync(new() { Path = Path.Combine(output, width + "-checkpoint-" + (index + 1) + ".png") });
        }
        Require(comparisons[0][2].GetString() == comparisons[2][2].GetString() && comparisons[2][1].GetString() == comparisons[2][2].GetString(), "REPORT-IDENTITY", "retain the same observed catalog and detail identity");
        var pngs = await detail.Locator("a[data-atf-screenshot='base64']").EvaluateAllAsync<string[]>("links=>links.map(a=>a.getAttribute('href'))");
        Require(pngs.Length == 4, "REPORT-SCREENSHOT", "retain one inline screenshot owner per comparison");
        distinctViewportPngs = pngs.Distinct().Count();
        Require(distinctViewportPngs >= 2, "REPORT-SCREENSHOT", "retain distinct catalog and detail observations");
        foreach (var png in pngs)
        {
            Require(png.StartsWith("data:image/png;base64,", StringComparison.Ordinal), "REPORT-SCREENSHOT", "embed each original PNG in the report");
            var bytes = Convert.FromBase64String(png["data:image/png;base64,".Length..]);
            Require(bytes.Length >= 24 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) && System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4)) == 1440 && System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4)) == 900, "REPORT-SCREENSHOT", "preserve a valid PNG with the full configured 1440 by 900 viewport");
        }
        actions = await actionOwners.EvaluateAllAsync<JsonElement>("owners=>owners.map(o=>Array.from(o.querySelectorAll('tbody > tr'),r=>Array.from(r.cells,c=>c.innerText.trim())))");
        Require(actions[0].GetArrayLength() == 2 && actions[1].GetArrayLength() == 1, "REPORT-OWNER", "attach the three completed mechanics once to their next checkpoint");
        Require(actions[0][0][0].GetString()!.StartsWith("Open page", StringComparison.Ordinal) && actions[0][1][0].GetString()!.StartsWith("Observe first catalog product", StringComparison.Ordinal) && actions[1][0][0].GetString()!.StartsWith("Open the selected product", StringComparison.Ordinal), "REPORT-ORDER", "preserve the existing source-authored mechanic order");
        var semantics = ReportEvidenceRules.Inspect(comparisons, actions);
        Require(semantics.Count == 0, "REPORT-EVIDENCE", string.Join("; ", semantics.Select(finding => finding.Message + ". " + finding.Hint)));
        foreach (var owner in await actionOwners.AllAsync())
        {
            await owner.Locator("summary").ClickAsync();
            Require(!await owner.Locator("table").IsVisibleAsync(), "REPORT-DISCLOSURE", "closing Actions must hide its own table");
            await owner.Locator("summary").ClickAsync();
            Require(await owner.Locator("table").IsVisibleAsync(), "REPORT-DISCLOSURE", "reopening Actions must restore its own table");
        }
        var phases = await detail.Locator(".card[data-atf-node-role='phase']").EvaluateAllAsync<string[]>("cards=>cards.map(c=>c.getAttribute('data-atf-phase-name'))");
        Require(phases.SequenceEqual(new[] { "setup", "test-body", "teardown" }), "REPORT-PHASE", "preserve the SETUP, TEST BODY and TEARDOWN hierarchy");
        var evidence = await page.EvaluateAsync<JsonElement>("""
            (()=>{
              const visible=e=>e.getBoundingClientRect().height>0;
              const detail=document.querySelector('#test-view .test-content-detail');
              const list=document.querySelector('#test-view .test-list').getBoundingClientRect();
              const pane=document.querySelector('#test-view .test-content').getBoundingClientRect();
              const tables=Array.from(detail.querySelectorAll('table.helm-validation-table,table.atf-ui-action-table')).filter(visible);
              const clipped=[];
              for(const table of tables)for(const cell of table.querySelectorAll('th,td')){
                const box=cell.getBoundingClientRect(),range=document.createRange();range.selectNodeContents(cell);
                if(Array.from(range.getClientRects()).some(r=>r.left<box.left-1||r.right>box.right+1))clipped.push(cell.innerText);
              }
              const scrolls=tables.filter(t=>t.getBoundingClientRect().width>t.parentElement.clientWidth+1||t.parentElement.scrollWidth>t.parentElement.clientWidth+1);
              return {width:innerWidth,horizontalOverflow:document.documentElement.scrollWidth>innerWidth+1,comparisonTables:detail.querySelectorAll('table.helm-validation-table').length,nativeDisclosureToggles:detail.querySelectorAll('details.atf-ui-action-sequence').length,
                navigatorVisible:list.left>=69&&list.right<=pane.left+1,navigatorWidth:list.width,navigatorLeft:list.left,detailLeft:pane.left,detailWidth:pane.width,
                tableOverflows:scrolls.length,clippedCells:clipped.length,clippedText:clipped};
            })()
            """);
        metrics.Add(evidence);
        Require(!evidence.GetProperty("horizontalOverflow").GetBoolean() && evidence.GetProperty("navigatorVisible").GetBoolean(), "REPORT-GEOMETRY", "keep navigation and the complete report inside the viewport");
        Require(evidence.GetProperty("tableOverflows").GetInt32() == 0 && evidence.GetProperty("clippedCells").GetInt32() == 0, "REPORT-READABILITY", "provide enough table space; do not hide overflow or clip evidence text");
        Require(width != 1100 || evidence.GetProperty("detailWidth").GetDouble() >= 760, "REPORT-READABILITY", "reserve the compact navigator and a readable evidence pane at 1100 px");
    }
    Require(externalRequests.Count == 0 && pageErrors.Count == 0, "REPORT-OFFLINE", "retain a self-contained report without external requests or page errors");
}
catch (Exception failure) { findings.Add(failure.Message); Console.Error.WriteLine(failure); }
var acceptance = new { status = findings.Count == 0 ? "PASSED" : "FAILED", html = input, htmlSha256 = Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(input))), comparisons, actions, distinctViewportPngs, viewport = "1440 x 900", metrics, pageErrors, externalRequests, findings };
await File.WriteAllTextAsync(Path.Combine(output, "acceptance.json"), JsonSerializer.Serialize(acceptance, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine(acceptance.status + ": artifact rendering and source-owned catalog evidence");
return findings.Count == 0 ? 0 : 1;
