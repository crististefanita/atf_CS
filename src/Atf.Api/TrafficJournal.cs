using System.Diagnostics;
using System.Text.RegularExpressions;
using Atf.Core;

namespace Atf.Api;

/// <summary>Stores bounded, origin-scoped observations of traffic already sent by a browser.</summary>
public sealed partial class TrafficJournal
{
    private readonly object gate = new();
    private readonly Uri origin;
    private readonly int limit;
    private readonly SortedDictionary<long, NetworkExchange> completed = new();
    private readonly SortedDictionary<long, Diagnostic> diagnostics = new();
    private long sequence;
    private long discarded;
    private long discardedDiagnostics;

    public TrafficJournal(Uri origin, int limit)
    {
        ArgumentNullException.ThrowIfNull(origin);
        if (!origin.IsAbsoluteUri || origin.Scheme is not ("http" or "https") || origin.Host.Length == 0
            || origin.UserInfo.Length != 0 || origin.Query.Length != 0 || origin.Fragment.Length != 0 || limit is < 1 or > 1024)
            throw new ArgumentException("Capture requires a bounded HTTP(S) origin.");

        this.origin = origin;
        this.limit = limit;
    }

    public Pending? Request(string? method, string? url, string? body)
    {
        if (method is null || !MethodPattern().IsMatch(method) || method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase)
            || !Uri.TryCreate(url, UriKind.Absolute, out var address) || !SameOrigin(address) || address.Fragment.Length != 0)
            return null;

        var target = WithoutPrivateQueryValues(address);
        lock (gate) return new(this, ++sequence, method.ToUpperInvariant(), target, JsonEvidence.Sanitized(body));
    }

    public void Complete(Pending? pending, int status, string? body) =>
        Complete(pending, status, body, "", pending is null ? 0
            : (long)(Stopwatch.GetElapsedTime(pending.Started).TotalMilliseconds * 1_000_000));

    public void Complete(Pending? pending, int status, string? body, string contentType, long elapsedNanos)
    {
        if (pending is null) return;
        var row = new NetworkExchange(pending.Sequence, pending.Method, pending.Url, status, pending.RequestJson,
            JsonEvidence.Sanitized(body), contentType, elapsedNanos);
        lock (gate)
        {
            Settle(pending);
            completed.Add(row.Sequence, row);
            if (completed.Count <= limit) return;
            var oldest = completed.First().Key;
            completed.Remove(oldest);
            discarded = Math.Max(discarded, oldest);
        }
    }

    public void Failed(Pending? pending, string reason)
    {
        if (pending is null) return;
        if (!ReasonPattern().IsMatch(reason)) throw new ArgumentException("Use a stable capture diagnostic code.", nameof(reason));
        lock (gate)
        {
            Settle(pending);
            diagnostics.Add(pending.Sequence, new(pending.Sequence, pending.Method, reason));
            if (diagnostics.Count <= limit) return;
            var oldest = diagnostics.First().Key;
            diagnostics.Remove(oldest);
            discardedDiagnostics = Math.Max(discardedDiagnostics, oldest);
        }
    }

    public long Marker()
    {
        lock (gate) return sequence;
    }

    public IReadOnlyList<NetworkExchange> Since(long marker)
    {
        lock (gate)
        {
            if (marker < discarded || marker < 0 || marker > sequence)
                throw new InvalidOperationException("Traffic window requires a valid marker and retained capture history.");
            return Array.AsReadOnly(completed.Values.Where(row => row.Sequence > marker).ToArray());
        }
    }

    public IReadOnlyList<Diagnostic> DiagnosticsSince(long marker)
    {
        lock (gate)
        {
            if (marker < 0 || marker > sequence) throw new InvalidOperationException("Invalid traffic diagnostic marker.");
            var rows = new List<Diagnostic>();
            if (marker < discardedDiagnostics)
                rows.Add(new(discardedDiagnostics, "CAPTURE", "diagnostic-history-truncated"));
            rows.AddRange(diagnostics.Values.Where(row => row.Sequence > marker));
            return rows.AsReadOnly();
        }
    }

    private void Settle(Pending pending)
    {
        if (!ReferenceEquals(pending.Owner, this) || pending.Terminal)
            throw new InvalidOperationException("A terminal or foreign traffic observation cannot be settled.");
        pending.Terminal = true;
    }

    private bool SameOrigin(Uri address) =>
        address.UserInfo.Length == 0 && address.Scheme.Equals(origin.Scheme, StringComparison.OrdinalIgnoreCase)
        && address.IdnHost.Equals(origin.IdnHost, StringComparison.OrdinalIgnoreCase) && address.Port == origin.Port;

    private static Uri WithoutPrivateQueryValues(Uri address)
    {
        if (address.Query.Length == 0) return address;
        var query = address.Query[1..].Split('&');
        for (var index = 0; index < query.Length; index++)
        {
            var part = query[index];
            var equals = part.IndexOf('=');
            var key = equals < 0 ? part : part[..equals];
            if (JsonEvidence.PrivateName(Uri.UnescapeDataString(key.Replace('+', ' '))))
                query[index] = key + "=%5Bredacted%5D";
        }
        return new UriBuilder(address) { Query = string.Join('&', query) }.Uri;
    }

    public sealed class Pending
    {
        internal Pending(TrafficJournal owner, long sequence, string method, Uri url, string requestJson)
        {
            Owner = owner;
            Sequence = sequence;
            Method = method;
            Url = url;
            RequestJson = requestJson;
        }

        internal TrafficJournal Owner { get; }
        internal bool Terminal { get; set; }
        internal long Started { get; } = Stopwatch.GetTimestamp();
        public long Sequence { get; }
        public string Method { get; }
        public Uri Url { get; }
        public string RequestJson { get; }
    }

    public sealed record Diagnostic(long Sequence, string Method, string Reason);

    [GeneratedRegex("^[A-Za-z]{1,32}$", RegexOptions.CultureInvariant)]
    private static partial Regex MethodPattern();

    [GeneratedRegex("^[a-z][a-z0-9-]{0,80}$", RegexOptions.CultureInvariant)]
    private static partial Regex ReasonPattern();
}
