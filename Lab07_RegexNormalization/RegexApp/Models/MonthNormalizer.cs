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

    private static readonly (string FullName, int Number, string Abbr)[] CanonicalFullMonths =
    [
        ("january", 1, "Jan"),
        ("february", 2, "Feb"),
        ("march", 3, "Mar"),
        ("april", 4, "Apr"),
        ("june", 6, "Jun"),
        ("july", 7, "Jul"),
        ("august", 8, "Aug"),
        ("september", 9, "Sep"),
        ("october", 10, "Oct"),
        ("november", 11, "Nov"),
        ("december", 12, "Dec")
    ];

    public bool TryNormalize(string rawMonth, out int monthNumber, out string normalizedAbbr) =>
        TryNormalize(rawMonth, out monthNumber, out normalizedAbbr, out _);

    public bool TryNormalize(string rawMonth, out int monthNumber, out string normalizedAbbr, out bool wasCorrected)
    {
        if (string.IsNullOrWhiteSpace(rawMonth))
        {
            monthNumber = 0;
            normalizedAbbr = string.Empty;
            wasCorrected = false;
            return false;
        }

        string trimmed = rawMonth.Trim();
        if (MonthMap.TryGetValue(trimmed, out var info))
        {
            monthNumber = info.Number;
            normalizedAbbr = info.Abbr;
            wasCorrected = false;
            return true;
        }

        if (TryCorrectMonth(trimmed.ToLowerInvariant(), out var corrected))
        {
            monthNumber = corrected.Number;
            normalizedAbbr = corrected.Abbr;
            wasCorrected = true;
            return true;
        }

        monthNumber = 0;
        normalizedAbbr = string.Empty;
        wasCorrected = false;
        return false;
    }

    private static bool TryCorrectMonth(string candidate, out (int Number, string Abbr) matched)
    {
        matched = default;
        if (candidate.Length < 4)
        {
            return false;
        }

        int matchCount = 0;
        foreach (var entry in CanonicalFullMonths)
        {
            bool isMatch = false;
            if (candidate.Length == entry.FullName.Length)
            {
                isMatch = IsSingleCharSubstitution(candidate, entry.FullName);
            }
            else if (entry.FullName.Length >= 7 && candidate.Length == entry.FullName.Length - 1)
            {
                isMatch = IsSingleCharDeletion(candidate, entry.FullName);
            }

            if (isMatch)
            {
                matched = (entry.Number, entry.Abbr);
                matchCount++;
                if (matchCount > 1)
                {
                    matched = default;
                    return false;
                }
            }
        }

        return matchCount == 1;
    }

    private static bool IsSingleCharSubstitution(string candidate, string fullName)
    {
        int diffIndex = -1;
        for (int i = 0; i < fullName.Length; i++)
        {
            if (candidate[i] != fullName[i])
            {
                if (diffIndex >= 0)
                {
                    return false;
                }
                diffIndex = i;
            }
        }

        if (diffIndex < 0)
        {
            return false;
        }

        char ch = candidate[diffIndex];
        return fullName.Length >= 6
            ? (ch is >= 'a' and <= 'z') || IsCorruptSymbolOrDigit(ch)
            : IsCorruptSymbolOrDigit(ch);
    }

    private static bool IsSingleCharDeletion(string candidate, string fullName)
    {
        int i = 0;
        int j = 0;
        bool skipped = false;

        while (i < candidate.Length && j < fullName.Length)
        {
            if (candidate[i] == fullName[j])
            {
                i++;
                j++;
            }
            else if (!skipped)
            {
                skipped = true;
                j++;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsCorruptSymbolOrDigit(char c) =>
        char.IsAsciiDigit(c) || c is '@' or '#' or '$' or '%' or '&' or '*';
}
