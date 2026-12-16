using RegexApp.Models;

namespace RegexApp.Tests;

public sealed class RegexNormalizationTests
{
    private readonly TextDateNormalizer _normalizer = new();

    [Theory]
    [InlineData("Contract signed 12-Jan", "Contract signed 12-Jan", "12-Jan")]
    [InlineData("Deadline: January 5", "Deadline: 05-Jan", "05-Jan")]
    [InlineData("Meeting on 05.Feb", "Meeting on 05-Feb", "05-Feb")]
    [InlineData("Audit May, 9 done", "Audit 09-May done", "09-May")]
    [InlineData("Report 16_July ready", "Report 16-Jul ready", "16-Jul")]
    [InlineData("Case insensitivity 7 september", "Case insensitivity 07-Sep", "07-Sep")]
    [InlineData("Short month 3_sept", "Short month 03-Sep", "03-Sep")]
    public void ProcessLine_ValidDates_NormalizesToDdMmm(
        string input,
        string expectedLine,
        string expectedDate)
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, input);

        Assert.True(record.IsNormalized);
        Assert.Equal(expectedLine, record.NormalizedLine);
        Assert.Equal(expectedDate, record.NormalizedDate);
    }

    [Theory]
    [InlineData("Glued token Julyfiyfuy16")]
    [InlineData("Prefix glued abc5-May")]
    [InlineData("Suffix glued 12-JanX")]
    [InlineData("Plain text without any dates")]
    public void ProcessLine_NoMatchOrGluedToken_KeepsLineUnchanged(string input)
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, input);

        Assert.False(record.IsNormalized);
        Assert.Equal(input, record.NormalizedLine);
    }

    [Theory]
    [InlineData("Invalid day 31-Feb")]
    [InlineData("Zero day 0-May")]
    [InlineData("Day 31 in April 31-Apr")]
    [InlineData("Unknown month 14-Foo")]
    public void ProcessLine_InvalidDateOrMonth_RejectsAndKeepsOriginal(string input)
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, input);

        Assert.False(record.IsNormalized);
        Assert.Equal(input, record.NormalizedLine);
        Assert.Equal("—", record.NormalizedDate);
    }

    [Fact]
    public void ProcessLine_MultipleDatesInSingleLine_NormalizesBothIndependently()
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, "From 1-May to June 10");

        Assert.True(record.IsNormalized);
        Assert.Equal("From 01-May to 10-Jun", record.NormalizedLine);
        Assert.Equal("01-May, 10-Jun", record.NormalizedDate);
    }
}
