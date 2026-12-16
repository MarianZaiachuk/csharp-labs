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

    private const string MonthPattern =
        @"(?:january|jan|february|feb|march|mar|april|apr|may|june|jun|july|jul|august|aug|september|sept|sep|october|oct|november|nov|december|dec)";

    private const string Pattern =
        @"(?<![a-z0-9])" +
        @"(?:" +
            @"(?<day>\d{1,2})" + SeparatorPattern + @"(?<month>" + MonthPattern + @")" +
            @"|" +
            @"(?<month>" + MonthPattern + @")" + SeparatorPattern + @"(?<day>\d{1,2})" +
        @")" +
        @"(?![a-z0-9])";

    private static readonly Regex DateRegex = new(
        Pattern,
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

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
