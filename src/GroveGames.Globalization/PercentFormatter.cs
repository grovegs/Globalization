using System;
using System.Globalization;

namespace GroveGames.Globalization;

public static class PercentFormatter
{
    public const int MaxLength = 32;

    private const long PercentExponent = 2L;
    private const long CompactExponent = 4L;
    private const double CompactThresholdUnits = 1_000_000d;
    private const int PlainDecimals = 2;
    private const char PercentSign = '%';

    public static string Format(int value)
    {
        return Format((double)value);
    }

    public static string Format(long value)
    {
        return Format((double)value);
    }

    public static string Format(float value)
    {
        Span<char> buffer = stackalloc char[MaxLength];
        return TryFormat(value, buffer, out var written) ? new string(buffer.Slice(0, written)) : value.ToString("P2", CultureInfo.InvariantCulture);
    }

    public static string Format(double value)
    {
        Span<char> buffer = stackalloc char[MaxLength];
        return TryFormat(value, buffer, out var written) ? new string(buffer.Slice(0, written)) : value.ToString("P2", CultureInfo.InvariantCulture);
    }

    public static bool TryFormat(long value, Span<char> destination, out int charsWritten)
    {
        return TryFormat((double)value, destination, out charsWritten);
    }

    public static bool TryFormat(float value, Span<char> destination, out int charsWritten)
    {
        return TryFormat((double)value, destination, out charsWritten);
    }

    public static bool TryFormat(double value, Span<char> destination, out int charsWritten)
    {
        var percentage = value * 100d;

        if (double.IsInfinity(percentage) && double.IsFinite(value))
        {
            return TryFormat(value, 0L, destination, out charsWritten);
        }

        return TryFormatPercentage(percentage, destination, out charsWritten);
    }

    public static bool TryFormat(double mantissa, long exponent, Span<char> destination, out int charsWritten)
    {
        if (mantissa == 0d || double.IsNaN(mantissa) || double.IsInfinity(mantissa))
        {
            return TryFormat(mantissa, destination, out charsWritten);
        }

        if (exponent > CompactFormatter.MaxExponent || exponent < -CompactFormatter.MaxExponent)
        {
            charsWritten = 0;
            return false;
        }

        var magnitude = Math.Abs(mantissa);
        CompactFormatter.Normalize(ref magnitude, ref exponent);
        var normalized = mantissa < 0d ? -magnitude : magnitude;
        var percentExponent = exponent + PercentExponent;

        if (percentExponent < CompactExponent && CompactFormatter.RoundToUnits(magnitude * Math.Pow(10d, percentExponent), PlainDecimals, NumberRounding.Nearest) < CompactThresholdUnits)
        {
            return TryFormatPlain(normalized * Math.Pow(10d, exponent) * 100d, destination, out charsWritten);
        }

        if (!CompactFormatter.TryFormat(normalized, percentExponent, NumberRounding.Nearest, destination, out var written) || written >= destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        destination[written] = PercentSign;
        charsWritten = written + 1;
        return true;
    }

    public static bool TryParse(ReadOnlySpan<char> text, out double value)
    {
        value = 0d;

        if (!TryParse(text, out var mantissa, out var exponent))
        {
            return false;
        }

        var result = mantissa * Math.Pow(10d, exponent);

        if (double.IsInfinity(result))
        {
            return false;
        }

        value = result;
        return true;
    }

    public static bool TryParse(ReadOnlySpan<char> text, out double mantissa, out long exponent)
    {
        mantissa = 0d;
        exponent = 0L;

        if (text.Length < 2 || text[text.Length - 1] != PercentSign || !CompactFormatter.TryParse(text.Slice(0, text.Length - 1), out var parsed, out var parsedExponent))
        {
            return false;
        }

        mantissa = parsed;
        exponent = parsedExponent - PercentExponent;
        return true;
    }

    private static bool TryFormatPercentage(double percentage, Span<char> destination, out int charsWritten)
    {
        if (double.IsNaN(percentage) || double.IsInfinity(percentage))
        {
            return percentage.TryFormat(destination, out charsWritten, default, CultureInfo.InvariantCulture);
        }

        if (CompactFormatter.RoundToUnits(Math.Abs(percentage), PlainDecimals, NumberRounding.Nearest) >= CompactThresholdUnits)
        {
            return TryFormat(percentage, -PercentExponent, destination, out charsWritten);
        }

        return TryFormatPlain(percentage, destination, out charsWritten);
    }

    private static bool TryFormatPlain(double percentage, Span<char> destination, out int charsWritten)
    {
        var total = (long)CompactFormatter.RoundToUnits(Math.Abs(percentage), PlainDecimals, NumberRounding.Nearest);
        var writer = new FormatWriter(destination);

        if (percentage < 0d && total != 0L)
        {
            writer.Write('-');
        }

        var whole = total / 100;
        var fraction = (int)(total % 100);

        writer.Write(whole);

        if (fraction != 0)
        {
            writer.Write('.');

            if (fraction % 10 == 0)
            {
                writer.Write((char)('0' + fraction / 10));
            }
            else
            {
                writer.WriteTwoDigits(fraction);
            }
        }

        writer.Write('%');
        return writer.Complete(out charsWritten);
    }
}
