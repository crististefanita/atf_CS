using System.Runtime.ExceptionServices;
namespace Atf.Core;

public static class FailurePreservation
{
    public static void Suppress(Exception primary, Exception next)
    {
        if (ReferenceEquals(primary, next)) return;
        if (primary.Data["Atf.Suppressed"] is not List<Exception> failures)
        {
            failures = [];
            primary.Data["Atf.Suppressed"] = failures;
        }
        failures.Add(next);
    }

    public static Task CloseAllAsync(params IAsyncDisposable?[] resources) =>
        ReleaseAsync(resources.OfType<IAsyncDisposable>().Select(resource => new Func<ValueTask>(resource.DisposeAsync)).ToArray());

    /// <summary>Attempt every release, retaining the first cause and the order of later failures.</summary>
    public static async Task ReleaseAsync(params Func<ValueTask>[] releases)
    {
        Exception? primary = null;
        foreach (var release in releases)
        {
            try { await release(); }
            catch (Exception next)
            {
                if (primary == null) primary = next;
                else Suppress(primary, next);
            }
        }
        if (primary != null) ExceptionDispatchInfo.Capture(primary).Throw();
    }

    public static async Task SuppressReleaseAsync(Exception primary, params Func<ValueTask>[] releases)
    {
        foreach (var release in releases)
        {
            try { await release(); }
            catch (Exception next) { Suppress(primary, next); }
        }
    }
}
