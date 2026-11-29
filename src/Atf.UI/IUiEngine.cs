using Atf.Core;
namespace Atf.UI;

public interface IUiEngine : IAsyncDisposable
{
    Task NavigateAsync(Uri url); Task ClickAsync(string css); Task FillAsync(string css, string value);
    Task<string> TextAsync(string css); Task<Uri> CurrentUrlAsync(); Task<byte[]> ScreenshotAsync();
    string Description { get; }
}
public interface IUiEngineProvider { Engine Engine { get; } Task<IUiEngine> OpenAsync(RunConfiguration configuration); }
public static class UiEngines
{
    public static IUiEngineProvider Select(Engine requested, IEnumerable<IUiEngineProvider> providers)
    {
        var selected = providers.Where(p => p.Engine == requested).ToArray();
        return selected.Length == 1 ? selected[0] : throw new InvalidOperationException("Exactly one provider is required for " + requested + "; inspect provider composition");
    }
    public static Task<IUiEngine> OpenAsync(RunConfiguration configuration, IEnumerable<IUiEngineProvider> providers) => Select(configuration.Engine, providers).OpenAsync(configuration);
}
