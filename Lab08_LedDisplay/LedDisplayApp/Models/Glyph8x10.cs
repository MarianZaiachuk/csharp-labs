using System.Globalization;

namespace LedDisplayApp.Models;

public sealed class Glyph8x10
{
    public const int Width = 8;
    public const int Height = 10;

    private readonly byte[] _rows;

    public Glyph8x10(byte[] rows)
    {
        if (rows == null || rows.Length != Height)
        {
            throw new ArgumentException($"Гліф має містити рівно {Height} байтів (по одному на кожен рядок).", nameof(rows));
        }

        _rows = (byte[])rows.Clone();
    }

    public IReadOnlyList<byte> Rows => _rows;

    public byte[] ToByteArray() => (byte[])_rows.Clone();

    public bool GetPixel(int x, int y)
    {
        ValidateCoordinates(x, y);
        int bitIndex = 7 - x;
        return (_rows[y] & (1 << bitIndex)) != 0;
    }

    public bool GetPixelByShift(int x, int y)
    {
        ValidateCoordinates(x, y);
        int bitIndex = 7 - x;
        return ((_rows[y] >> bitIndex) & 1) == 1;
    }

    public void SetPixel(int x, int y, bool isOn)
    {
        ValidateCoordinates(x, y);
        int bitIndex = 7 - x;
        byte mask = (byte)(1 << bitIndex);

        if (isOn)
        {
            _rows[y] = (byte)(_rows[y] | mask);
        }
        else
        {
            _rows[y] = (byte)(_rows[y] & ~mask);
        }
    }

    public void TogglePixel(int x, int y)
    {
        ValidateCoordinates(x, y);
        int bitIndex = 7 - x;
        _rows[y] = (byte)(_rows[y] ^ (1 << bitIndex));
    }

    public void Clear()
    {
        Array.Clear(_rows, 0, _rows.Length);
    }

    public void Invert()
    {
        for (int y = 0; y < Height; y++)
        {
            _rows[y] = (byte)~_rows[y];
        }
    }

    public string ToHexString()
    {
        return string.Join(", ", _rows.Select(b => $"0x{b:X2}"));
    }

    public static bool TryParseHex(string? hexInput, out Glyph8x10? glyph, out string error)
    {
        glyph = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(hexInput))
        {
            error = "Введіть 10 байтів у шістнадцятковому форматі.";
            return false;
        }

        string[] tokens = hexInput.Split(
            new[] { ',', ';', ' ', '\t', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length != Height)
        {
            error = $"Потрібно рівно {Height} байтів, а отримано {tokens.Length}.";
            return false;
        }

        var bytes = new byte[Height];
        for (int i = 0; i < Height; i++)
        {
            string token = tokens[i].Trim();
            if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                token = token[2..];
            }

            if (!byte.TryParse(token, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out bytes[i]))
            {
                error = $"Некоректний HEX-байт на позиції {i + 1}: \"{tokens[i]}\".";
                return false;
            }
        }

        glyph = new Glyph8x10(bytes);
        return true;
    }

    private static void ValidateCoordinates(int x, int y)
    {
        if (x < 0 || x >= Width)
        {
            throw new ArgumentOutOfRangeException(nameof(x), $"Координата X має бути в межах 0..{Width - 1}.");
        }

        if (y < 0 || y >= Height)
        {
            throw new ArgumentOutOfRangeException(nameof(y), $"Координата Y має бути в межах 0..{Height - 1}.");
        }
    }
}
