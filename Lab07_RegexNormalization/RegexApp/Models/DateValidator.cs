using System.Globalization;

namespace RegexApp.Models;

public sealed class DateValidator
{
    public bool TryValidateAndFormat(
        string rawDay,
        string normalizedMonthAbbr,
        out int dayNumber,
        out string normalizedDate)
    {
        normalizedDate = string.Empty;

        if (!int.TryParse(rawDay, NumberStyles.None, CultureInfo.InvariantCulture, out dayNumber))
        {
            return false;
        }

        if (dayNumber < 1 || dayNumber > 31 || string.IsNullOrWhiteSpace(normalizedMonthAbbr))
        {
            return false;
        }

        string candidateText = $"{dayNumber:00}-{normalizedMonthAbbr}";
        if (!DateOnly.TryParseExact(
                candidateText,
                "dd-MMM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly parsed))
        {
            return false;
        }

        normalizedDate = parsed.ToString("dd-MMM", CultureInfo.InvariantCulture);
        return true;
    }
}
