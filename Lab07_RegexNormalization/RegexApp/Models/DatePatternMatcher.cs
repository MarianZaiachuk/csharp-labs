using System.Text.RegularExpressions;

namespace RegexApp.Models;

public sealed record DateMatchCandidate(
    int Index,
    int Length,
    string RawMatch,
    string RawDay,
    string RawMonth);

public sealed class DatePatternMatcher
{
    private const string SeparatorPattern = @"(?:[ \t]*,[ \t]*|[ \t]*[._-][ \t]*|[ \t]+)";
    private const string CorruptSymbolClass = @"[@#$%&*0-9]";
    private const string CorruptAnyClass = @"[a-z@#$%&*0-9]";
    private const string BoundaryChars = @"a-z0-9@#$%&*";

    private static readonly string Pattern = BuildPattern();

    private static readonly Regex DateRegex = new(
        Pattern,
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static string BuildPattern()
    {
        string monthPattern = "(?:" + BuildMonthPattern() + ")";
        return $@"(?<![{BoundaryChars}])(?:(?<day>\d{{1,2}}){SeparatorPattern}(?<month>{monthPattern})|(?<month>{monthPattern}){SeparatorPattern}(?<day>\d{{1,2}}))(?![{BoundaryChars}])";
    }

    private static string BuildMonthPattern()
    {
        string[] exactVariants =
        [
            "january", "february", "march", "april", "may", "june",
            "july", "august", "september", "october", "november", "december",
            "sept", "jan", "feb", "mar", "apr", "jun", "jul", "aug", "sep", "oct", "nov", "dec"
        ];

        string[] longMonths =
        [
            "january", "february", "august", "september", "october", "november", "december"
        ];

        string[] mediumMonths =
        [
            "march", "april", "june", "july"
        ];

        string[] deletableMonths =
        [
            "january", "february", "september", "october", "november", "december"
        ];

        var alternatives = new List<string>(exactVariants);

        foreach (string month in longMonths)
        {
            for (int i = 0; i < month.Length; i++)
            {
                alternatives.Add(month[..i] + CorruptAnyClass + month[(i + 1)..]);
            }
        }

        foreach (string month in mediumMonths)
        {
            for (int i = 0; i < month.Length; i++)
            {
                alternatives.Add(month[..i] + CorruptSymbolClass + month[(i + 1)..]);
            }
        }

        foreach (string month in deletableMonths)
        {
            for (int i = 0; i < month.Length; i++)
            {
                alternatives.Add(month[..i] + month[(i + 1)..]);
            }
        }

        return string.Join("|", alternatives);
    }

    public IReadOnlyList<DateMatchCandidate> FindCandidates(string line)
    {
        if (string.IsNullOrEmpty(line))
        {
            return Array.Empty<DateMatchCandidate>();
        }

        MatchCollection matches = DateRegex.Matches(line);
        var list = new List<DateMatchCandidate>(matches.Count);
        foreach (Match match in matches)
        {
            list.Add(new DateMatchCandidate(
                match.Index,
                match.Length,
                match.Value,
                match.Groups["day"].Value,
                match.Groups["month"].Value));
        }

        return list;
    }

    public string ReplaceMatches(string line, MatchEvaluator evaluator)
    {
        if (string.IsNullOrEmpty(line))
        {
            return line;
        }

        return DateRegex.Replace(line, evaluator);
    }
}
