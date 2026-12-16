using System.Text.RegularExpressions;

namespace RegexApp.Models;

public sealed class TextDateNormalizer
{
    private readonly DatePatternMatcher _matcher = new();
    private readonly MonthNormalizer _monthNormalizer = new();
    private readonly DateValidator _validator = new();

    public IReadOnlyList<NormalizedRecord> ProcessText(string? inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return Array.Empty<NormalizedRecord>();
        }

        string[] lines = inputText.Replace("\r\n", "\n").Split('\n');
        var results = new List<NormalizedRecord>(lines.Length);

        for (int i = 0; i < lines.Length; i++)
        {
            results.Add(ProcessLine(i + 1, lines[i]));
        }

        return results;
    }

    public NormalizedRecord ProcessLine(int lineNumber, string line)
    {
        IReadOnlyList<DateMatchCandidate> candidates = _matcher.FindCandidates(line);
        if (candidates.Count == 0)
        {
            return new NormalizedRecord
            {
                LineNumber = lineNumber,
                SourceLine = line,
                NormalizedLine = line,
                Status = "Дату не знайдено",
                IsNormalized = false
            };
        }

        var normalizedDates = new List<string>();
        var extractedDays = new List<string>();
        var extractedMonths = new List<string>();
        var corrections = new List<string>();
        string failureStatus = string.Empty;

        string normalizedLine = _matcher.ReplaceMatches(line, match =>
        {
            string rawDay = match.Groups["day"].Value;
            string rawMonth = match.Groups["month"].Value;

            if (!_monthNormalizer.TryNormalize(rawMonth, out _, out string monthAbbr, out bool wasCorrected))
            {
                if (string.IsNullOrEmpty(failureStatus))
                {
                    failureStatus = $"Невідомий місяць: {rawMonth}";
                }
                return match.Value;
            }

            if (!_validator.TryValidateAndFormat(rawDay, monthAbbr, out int dayNum, out string formatted))
            {
                if (string.IsNullOrEmpty(failureStatus))
                {
                    failureStatus = $"Некоректна дата: {rawDay}-{monthAbbr}";
                }
                return match.Value;
            }

            if (wasCorrected)
            {
                corrections.Add($"{rawMonth} → {monthAbbr}");
            }

            extractedDays.Add(dayNum.ToString("00"));
            extractedMonths.Add(monthAbbr);
            normalizedDates.Add(formatted);
            return formatted;
        });

        bool anyNormalized = normalizedDates.Count > 0;
        string status;
        if (anyNormalized)
        {
            if (!string.IsNullOrEmpty(failureStatus))
            {
                status = $"Частково ({failureStatus})";
            }
            else if (corrections.Count > 0)
            {
                status = $"Нормалізовано (виправлено: {string.Join(", ", corrections)})";
            }
            else
            {
                status = "Нормалізовано";
            }
        }
        else
        {
            status = failureStatus;
        }

        return new NormalizedRecord
        {
            LineNumber = lineNumber,
            SourceLine = line,
            ExtractedDay = anyNormalized ? string.Join(", ", extractedDays) : candidates[0].RawDay,
            ExtractedMonth = anyNormalized ? string.Join(", ", extractedMonths) : candidates[0].RawMonth,
            NormalizedDate = anyNormalized ? string.Join(", ", normalizedDates) : "—",
            NormalizedLine = normalizedLine,
            Status = status,
            IsNormalized = anyNormalized
        };
    }
}
