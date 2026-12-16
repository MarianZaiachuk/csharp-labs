namespace RegexApp.Models;

public sealed class NormalizedRecord
{
    public int LineNumber { get; init; }
    public string SourceLine { get; init; } = string.Empty;
    public string ExtractedDay { get; init; } = "—";
    public string ExtractedMonth { get; init; } = "—";
    public string NormalizedDate { get; init; } = "—";
    public string NormalizedLine { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool IsNormalized { get; init; }
}
