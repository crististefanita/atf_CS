namespace Atf.Core;

/// <summary>One read of the first matching element and the total matching count.</summary>
public sealed record ElementState(string Text, string Value, string Href, string SelectedText, string Display,
    string Visibility, bool Visible, bool Enabled, int Count, double Width, double Height)
{
    public static ElementState Absent { get; } = new("", "", "", "", "", "", false, false, 0, 0, 0);
}
