namespace RegexApp.Models;

public sealed class MonthNormalizer
{
    private static readonly Dictionary<string, (int Number, string Abbr)> MonthMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["jan"] = (1, "Jan"),
            ["january"] = (1, "Jan"),
            ["feb"] = (2, "Feb"),
            ["february"] = (2, "Feb"),
            ["mar"] = (3, "Mar"),
            ["march"] = (3, "Mar"),
            ["apr"] = (4, "Apr"),
            ["april"] = (4, "Apr"),
            ["may"] = (5, "May"),
            ["jun"] = (6, "Jun"),
            ["june"] = (6, "Jun"),
            ["jul"] = (7, "Jul"),
            ["july"] = (7, "Jul"),
            ["aug"] = (8, "Aug"),
            ["august"] = (8, "Aug"),
            ["sep"] = (9, "Sep"),
            ["sept"] = (9, "Sep"),
            ["september"] = (9, "Sep"),
            ["oct"] = (10, "Oct"),
            ["october"] = (10, "Oct"),
            ["nov"] = (11, "Nov"),
            ["november"] = (11, "Nov"),
            ["dec"] = (12, "Dec"),
            ["december"] = (12, "Dec")
        };

    public bool TryNormalize(string rawMonth, out int monthNumber, out string normalizedAbbr)
    {
        if (!string.IsNullOrWhiteSpace(rawMonth) &&
            MonthMap.TryGetValue(rawMonth.Trim(), out var info))
        {
            monthNumber = info.Number;
            normalizedAbbr = info.Abbr;
            return true;
        }

        monthNumber = 0;
        normalizedAbbr = string.Empty;
        return false;
    }
}
