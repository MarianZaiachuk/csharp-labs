using LedDisplayApp.Models;

namespace LedDisplayApp.Tests;

public sealed class LedDisplayTests
{
    [Fact]
    public void Glyph8x10_DefaultLetterA_HasExpectedEdgeAndCenterBits()
    {
        var font = new BitmapFont8x10();
        Glyph8x10 glyphA = font.GetGlyph('A');

        Assert.Equal(
            "0x18, 0x24, 0x42, 0x7E, 0x42, 0x42, 0x42, 0x42, 0x42, 0x00",
            glyphA.ToHexString());

        Assert.False(glyphA.GetPixel(0, 0));
        Assert.True(glyphA.GetPixel(3, 0));
        Assert.True(glyphA.GetPixel(1, 3));
        Assert.True(glyphA.GetPixel(6, 3));
    }

    [Fact]
    public void Glyph8x10_SetAndToggleEdgeBitsD7AndD0_WorkCorrectly()
    {
        var glyph = new Glyph8x10(new byte[10]);

        glyph.SetPixel(0, 0, true);
        glyph.SetPixel(7, 9, true);

        Assert.Equal(0x80, glyph.Rows[0]);
        Assert.Equal(0x01, glyph.Rows[9]);
        Assert.True(glyph.GetPixel(0, 0));
        Assert.True(glyph.GetPixelByShift(7, 9));

        glyph.TogglePixel(0, 0);
        Assert.False(glyph.GetPixel(0, 0));
        Assert.Equal(0x00, glyph.Rows[0]);
    }

    [Fact]
    public void Glyph8x10_HexRoundTrip_PreservesExactBytes()
    {
        byte[] sourceBytes = { 0xFF, 0x81, 0x42, 0x24, 0x18, 0x18, 0x24, 0x42, 0x81, 0x00 };
        var original = new Glyph8x10(sourceBytes);

        string hex = original.ToHexString();
        bool parsed = Glyph8x10.TryParseHex(hex, out Glyph8x10? roundTripped, out string error);

        Assert.True(parsed, error);
        Assert.NotNull(roundTripped);
        Assert.Equal(sourceBytes, roundTripped.ToByteArray());
    }

    [Fact]
    public void Glyph8x10_InvalidHexOrBounds_ThrowsOrReturnsError()
    {
        var glyph = new Glyph8x10(new byte[10]);

        Assert.Throws<ArgumentOutOfRangeException>(() => glyph.GetPixel(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => glyph.SetPixel(0, 10, true));
        Assert.False(Glyph8x10.TryParseHex("0x10, 0x20", out _, out _));
        Assert.False(Glyph8x10.TryParseHex("0xZZ, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00", out _, out _));
    }

    [Fact]
    public void LedMarqueeEngine_StepLeft_ShiftsPixelsCyclicly()
    {
        var font = new BitmapFont8x10();
        var engine = new LedMarqueeEngine(font);
        engine.SetText("A");

        bool initialCol3Row0 = engine.GetPixel(3, 0);
        Assert.True(initialCol3Row0);

        engine.StepLeft();

        Assert.True(engine.GetPixel(2, 0));
        Assert.Equal(1, engine.ScrollOffset);

        for (int i = 1; i < engine.TotalColumns; i++)
        {
            engine.StepLeft();
        }

        Assert.Equal(0, engine.ScrollOffset);
        Assert.True(engine.GetPixel(3, 0));
    }
}
