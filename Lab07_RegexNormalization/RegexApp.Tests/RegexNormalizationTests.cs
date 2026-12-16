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

    [Theory]
    [InlineData("Invoice dated 15-@eptember", "Invoice dated 15-Sep", "15-Sep")]
    [InlineData("Delivery @eptember 5", "Delivery 05-Sep", "05-Sep")]
    [InlineData("Deadline is 12-@eptember!", "Deadline is 12-Sep!", "12-Sep")]
    [InlineData("Report 0ctober 12", "Report 12-Oct", "12-Oct")]
    [InlineData("Start J@nuary 3", "Start 03-Jan", "03-Jan")]
    [InlineData("Meeting M@rch 8", "Meeting 08-Mar", "08-Mar")]
    [InlineData("Typo Septamber 9", "Typo 09-Sep", "09-Sep")]
    [InlineData("Missing letter Septmber 4", "Missing letter 04-Sep", "04-Sep")]
    public void ProcessLine_CorruptedMonth_CorrectsAndNormalizes(
        string input,
        string expectedLine,
        string expectedDate)
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, input);

        Assert.True(record.IsNormalized);
        Assert.Equal(expectedLine, record.NormalizedLine);
        Assert.Equal(expectedDate, record.NormalizedDate);
        Assert.Contains("виправлено", record.Status);
    }

    [Theory]
    [InlineData("Two typos 12-@@ptember")]
    [InlineData("Double prefix @@eptember 5")]
    [InlineData("Email user@eptember 5")]
    [InlineData("Suffix glued 12-@eptemberX")]
    [InlineData("Match 12 items")]
    [InlineData("Invalid calendar 31-@eptember")]
    public void ProcessLine_OverCorruptedGluedOrRegularWord_KeepsUnchanged(string input)
    {
        NormalizedRecord record = _normalizer.ProcessLine(1, input);

        Assert.False(record.IsNormalized);
        Assert.Equal(input, record.NormalizedLine);
        Assert.Equal("—", record.NormalizedDate);
    }

    [Fact]
    public void MonthNormalizer_DistinguishesExactCorrectedAndRejected()
    {
        var monthNormalizer = new MonthNormalizer();

        Assert.True(monthNormalizer.TryNormalize("September", out int exactNum, out string exactAbbr, out bool exactCorrected));
        Assert.Equal(9, exactNum);
        Assert.Equal("Sep", exactAbbr);
        Assert.False(exactCorrected);

        Assert.True(monthNormalizer.TryNormalize("@eptember", out int corrNum, out string corrAbbr, out bool wasCorrected));
        Assert.Equal(9, corrNum);
        Assert.Equal("Sep", corrAbbr);
        Assert.True(wasCorrected);

        Assert.False(monthNormalizer.TryNormalize("Match", out _, out _, out _));
        Assert.False(monthNormalizer.TryNormalize("@@ptember", out _, out _, out _));
    }
}
