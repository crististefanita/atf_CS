using System.Runtime.ExceptionServices;
namespace Atf.Core;

public static class FailurePreservation
{
    public static void Suppress(Exception primary, Exception next)
    {
        if (ReferenceEquals(primary, next)) return;
        if (primary.Data["Atf.Suppressed"] is not List<Exception> failures) { failures = []; primary.Data["Atf.Suppressed"] = failures; }
        failures.Add(next);
    }
    public static async Task CloseAllAsync(params IAsyncDisposable?[] resources)
    {
        Exception? primary = null;
        foreach (var resource in resources) { if (resource == null) continue; try { await resource.DisposeAsync(); } catch (Exception failure) { if (primary == null) primary = failure; else Suppress(primary, failure); } }
        if (primary != null) ExceptionDispatchInfo.Capture(primary).Throw();
    }
}
