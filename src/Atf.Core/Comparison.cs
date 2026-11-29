namespace Atf.Core;

public sealed record Comparison
{
    public string Name { get; }
    public string Expected { get; }
    public string Actual { get; }
    public bool Passed { get; }
    public Comparison(string name, string expected, string actual, bool passed)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Expected = expected ?? throw new ArgumentNullException(nameof(expected));
        Actual = actual ?? throw new ArgumentNullException(nameof(actual));
        Passed = passed;
    }
    public static Comparison Text(string name, string? expected, string? actual) => new(name, expected ?? "null", actual ?? "null", expected == actual);
    public static Comparison NonBlank(string name, string? actual) => new(name, "nonblank text", actual ?? "null", !string.IsNullOrWhiteSpace(actual));
}
