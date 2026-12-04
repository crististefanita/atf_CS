using Atf.Core;
using Atf.Api;
namespace Atf.UI;

public interface IUiEngine : IAsyncDisposable
{
    Task NavigateAsync(Uri url); Task ClickAsync(string css); Task FillAsync(string css, string value);
    Task<string> TextAsync(string css); Task<Uri> CurrentUrlAsync(); Task<byte[]> ScreenshotAsync();
    string Description { get; }
    Task SelectAsync(string selector, string label) => throw new NotSupportedException("Selection is unavailable.");
    Task<ElementState> ObserveAsync(string selector) => throw new NotSupportedException("DOM observation is unavailable.");
    Task CaptureTrafficAsync(Uri origin) => throw new NotSupportedException("Passive traffic capture is unavailable.");
    Task<long> TrafficMarkerAsync() => throw new NotSupportedException("Passive traffic capture is unavailable.");
    Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => throw new NotSupportedException("Passive traffic capture is unavailable.");
    Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        Task.FromResult<IReadOnlyList<TrafficJournal.Diagnostic>>([]);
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
