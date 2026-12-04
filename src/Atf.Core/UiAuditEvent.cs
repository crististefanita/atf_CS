namespace Atf.Core;

public enum AuditKind { ACTION, VALIDATION, FAILURE }
public sealed class UiAuditEvent
{
    private readonly byte[] screenshot;
    public AuditKind Kind { get; }
    public string Title { get; }
    public string Target { get; }
    public IReadOnlyList<Comparison> Comparisons { get; }
    public IReadOnlyList<NetworkValidation> Exchanges { get; }
    public byte[] Screenshot => (byte[])screenshot.Clone();
    public long ElapsedNanos { get; }
    public Exception? Failure { get; }
    public UiAuditEvent(AuditKind kind, string title, string target, IEnumerable<Comparison> comparisons,
        byte[]? screenshot, long elapsedNanos, Exception? failure, IEnumerable<NetworkValidation>? exchanges = null)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(comparisons);
        if (!Enum.IsDefined(kind)) throw new ArgumentException("Unknown audit kind");
        var rows = comparisons.ToArray();
        var network = exchanges?.ToArray() ?? [];
        if (rows.Any(row => row is null)) throw new ArgumentException("Audit comparison rows cannot be null.", nameof(comparisons));
        if (network.Any(row => row is null)) throw new ArgumentException("Audit exchange rows cannot be null.", nameof(exchanges));
        if (elapsedNanos < 0 || kind == AuditKind.VALIDATION && rows.Length == 0)
            throw new ArgumentException("Audit kind requires valid comparison ownership and elapsed time.");
        if (kind == AuditKind.ACTION && (failure is not null || rows.Length != 0 || network.Length != 0)
            || kind == AuditKind.FAILURE && (failure is null || rows.Any(row => row.Passed) || network.Length != 0))
            throw new ArgumentException("Audit kind and failure evidence are contradictory.");

        Kind = kind;
        Title = title;
        Target = target;
        Comparisons = Array.AsReadOnly(rows);
        Exchanges = Array.AsReadOnly(network);
        this.screenshot = screenshot == null ? [] : (byte[])screenshot.Clone();
        ElapsedNanos = elapsedNanos;
        Failure = failure;
    }
}
public interface IUiAuditSink
{
    Task AcceptAsync(UiAuditEvent observation);
    Task<byte[]> CaptureAsync(Func<Task<byte[]>> observation) => observation();
}
