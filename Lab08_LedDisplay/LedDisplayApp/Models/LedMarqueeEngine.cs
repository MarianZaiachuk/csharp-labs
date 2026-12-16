namespace LedDisplayApp.Models;

public sealed class LedMarqueeEngine
{
    public const int MatrixWidth = 64;
    public const int MatrixHeight = Glyph8x10.Height;

    private readonly BitmapFont8x10 _font;
    private readonly ulong[] _frameRows = new ulong[MatrixHeight];
    private readonly List<Glyph8x10> _messageGlyphs = new();
    private string _text = string.Empty;
    private int _columnCursor;

    public LedMarqueeEngine(BitmapFont8x10 font)
    {
        _font = font ?? throw new ArgumentNullException(nameof(font));
        SetText("HELLO C#");
    }

    public string Text => _text;

    public int TotalColumns => Math.Max(MatrixWidth, _messageGlyphs.Count * Glyph8x10.Width);

    public int ScrollOffset => _columnCursor;

    public void SetText(string? text)
    {
        _text = string.IsNullOrEmpty(text) ? " " : text;
        RebuildGlyphStream();
        ResetScroll();
    }

    public void RefreshFontGlyphs()
    {
        RebuildGlyphStream();
        RenderInitialWindow();
    }

    public void ResetScroll()
    {
        _columnCursor = 0;
        RenderInitialWindow();
    }

    public void StepLeft()
    {
        int streamColumns = _messageGlyphs.Count * Glyph8x10.Width;
        if (streamColumns == 0)
        {
            return;
        }

        int incomingStreamCol = (_columnCursor + MatrixWidth) % streamColumns;
        int glyphIndex = incomingStreamCol / Glyph8x10.Width;
        int localX = incomingStreamCol % Glyph8x10.Width;
        Glyph8x10 glyph = _messageGlyphs[glyphIndex];

        for (int y = 0; y < MatrixHeight; y++)
        {
            ulong nextBit = glyph.GetPixel(localX, y) ? 1UL : 0UL;
            _frameRows[y] = (_frameRows[y] << 1) | nextBit;
        }

        _columnCursor = (_columnCursor + 1) % streamColumns;
    }

    public bool GetPixel(int x, int y)
    {
        if (x < 0 || x >= MatrixWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(x));
        }

        if (y < 0 || y >= MatrixHeight)
        {
            throw new ArgumentOutOfRangeException(nameof(y));
        }

        int bitPosition = MatrixWidth - 1 - x;
        return ((_frameRows[y] >> bitPosition) & 1UL) != 0UL;
    }

    private void RebuildGlyphStream()
    {
        _messageGlyphs.Clear();
        foreach (char ch in _text)
        {
            _messageGlyphs.Add(_font.GetGlyph(ch));
        }

        while (_messageGlyphs.Count < 8)
        {
            _messageGlyphs.Add(_font.GetGlyph(' '));
        }
    }

    private void RenderInitialWindow()
    {
        Array.Clear(_frameRows, 0, _frameRows.Length);
        int streamColumns = _messageGlyphs.Count * Glyph8x10.Width;
        if (streamColumns == 0)
        {
            return;
        }

        for (int x = 0; x < MatrixWidth; x++)
        {
            int colIndex = (_columnCursor + x) % streamColumns;
            int glyphIndex = colIndex / Glyph8x10.Width;
            int localX = colIndex % Glyph8x10.Width;
            Glyph8x10 glyph = _messageGlyphs[glyphIndex];

            for (int y = 0; y < MatrixHeight; y++)
            {
                if (glyph.GetPixel(localX, y))
                {
                    int bitPosition = MatrixWidth - 1 - x;
                    _frameRows[y] |= 1UL << bitPosition;
                }
            }
        }
    }
}
