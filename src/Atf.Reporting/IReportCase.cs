using Atf.Core;
namespace Atf.Reporting;

/// <summary>Invocation publication boundary; native resource release must survive its failure.</summary>
public interface IReportCase : IUiAuditSink, IAsyncDisposable
{
    bool Finished { get; }
    Task ReadyAsync(string browser);
    Task FailureAsync(string title, Exception cause, byte[]? screenshot = null);
    Task SkippedAsync(string reason);
    Task BeginCleanupAsync(Outcome outcome);
    Task<Outcome> FinishAsync(Outcome requested);
}
