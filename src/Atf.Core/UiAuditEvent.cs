namespace Atf.Core;

public enum AuditKind { ACTION, VALIDATION, FAILURE }
public sealed class UiAuditEvent
{
    private readonly byte[] screenshot;
    public AuditKind Kind { get; }
    public string Title { get; }
    public string Target { get; }
    public IReadOnlyList<Comparison> Comparisons { get; }
    public byte[] Screenshot => (byte[])screenshot.Clone();
    public long ElapsedNanos { get; }
    public Exception? Failure { get; }
    public UiAuditEvent(AuditKind kind, string title, string target, IEnumerable<Comparison> comparisons, byte[]? screenshot, long elapsedNanos, Exception? failure)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(comparisons);
        if (!Enum.IsDefined(kind)) throw new ArgumentException("Unknown audit kind");
        var rows = comparisons.ToArray();
        if (rows.Any(row => row == null)) throw new ArgumentException("Audit comparison rows cannot be null", nameof(comparisons));
        if (elapsedNanos < 0 || (kind == AuditKind.ACTION && rows.Length != 0) || (kind == AuditKind.VALIDATION && rows.Length == 0)) throw new ArgumentException("Audit kind requires valid comparison ownership and elapsed time");
        if (kind == AuditKind.ACTION && failure != null || kind == AuditKind.FAILURE && (failure == null || rows.Length != 0)) throw new ArgumentException("Audit kind and failure evidence are contradictory");
        Kind = kind; Title = title; Target = target; Comparisons = Array.AsReadOnly(rows); this.screenshot = screenshot == null ? [] : (byte[])screenshot.Clone(); ElapsedNanos = elapsedNanos; Failure = failure;
    }
}
public interface IUiAuditSink { Task AcceptAsync(UiAuditEvent observation); }
