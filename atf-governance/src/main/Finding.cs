namespace Atf.Governance;

public sealed record Finding(string Rule, string Path, string Message, string Hint)
{
    public override string ToString() => Rule + " " + Path + ": " + Message + "; Repair hint: " + Hint;
}
