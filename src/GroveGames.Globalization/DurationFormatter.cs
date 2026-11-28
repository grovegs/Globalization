using System;

namespace GroveGames.Globalization;

public static class DurationFormatter
{
    public const int MaxLength = 32;

    private const int Minute = 60;
    private const int Hour = Minute * 60;
    private const int Day = Hour * 24;
    private const int Tenths = 10;
    private const int Hundredths = 100;
    private const double MaxHundredths = (double)int.MaxValue * Hundredths;

    public static string Format(float seconds, DurationStyle style)
    {
        return Format(ToSeconds(Math.Floor(seconds)), style);
    }

    public static string Format(double seconds, DurationStyle style)
    {
        return Format(ToSeconds(Math.Truncate(seconds)), style);
    }

    public static string Format(long seconds, DurationStyle style)
    {
        return Format(ToSeconds(seconds), style);
    }

    public static string Format(int seconds, DurationStyle style)
    {
        Span<char> buffer = stackalloc char[MaxLength];
        TryFormat(seconds, style, buffer, out var written);
        return new string(buffer.Slice(0, written));
    }

    public static bool TryFormat(int seconds, DurationStyle style, Span<char> destination, out int charsWritten)
    {
        seconds = Math.Max(seconds, 0);
        var writer = new FormatWriter(destination);

        if (seconds >= Day)
        {
            WriteUnits(ref writer, seconds / Day, 'd', seconds % Day / Hour, 'h');
        }
        else if (style == DurationStyle.Digital)
        {
            WriteDigital(ref writer, seconds);
        }
        else if (seconds >= Hour)
        {
            WriteUnits(ref writer, seconds / Hour, 'h', seconds % Hour / Minute, 'm');
        }
        else if (seconds >= Minute)
        {
            WriteUnits(ref writer, seconds / Minute, 'm', seconds % Minute, 's');
        }
        else
        {
            writer.Write(seconds);
            writer.Write('s');
        }

        return writer.Complete(out charsWritten);
    }

    public static string FormatSeconds(float seconds)
    {
        Span<char> buffer = stackalloc char[MaxLength];
        TryFormatSeconds(seconds, buffer, out var written);
        return new string(buffer.Slice(0, written));
    }

    public static string FormatSeconds(long seconds)
    {
        return FormatSeconds(ToSeconds(seconds));
    }

    public static string FormatSeconds(int seconds)
    {
        Span<char> buffer = stackalloc char[MaxLength];
        TryFormatSeconds(seconds, buffer, out var written);
        return new string(buffer.Slice(0, written));
    }

    public static bool TryFormatSeconds(int seconds, Span<char> destination, out int charsWritten)
    {
        var writer = new FormatWriter(destination);
        writer.Write(Math.Max(seconds, 0));
        writer.Write('s');
        return writer.Complete(out charsWritten);
    }

    public static bool TryFormatSeconds(long seconds, Span<char> destination, out int charsWritten)
    {
        return TryFormatSeconds(ToSeconds(seconds), destination, out charsWritten);
    }

    public static bool TryFormatSeconds(float seconds, Span<char> destination, out int charsWritten)
    {
        var rounded = Math.Round((double)seconds * Hundredths, MidpointRounding.AwayFromZero);
        var hundredths = double.IsNaN(rounded) || rounded <= 0d ? 0L : rounded >= MaxHundredths ? (long)MaxHundredths : (long)rounded;
        var fraction = hundredths % Hundredths;
        var writer = new FormatWriter(destination);
        writer.Write(hundredths / Hundredths);

        if (fraction != 0L)
        {
            writer.Write('.');

            if (fraction % Tenths == 0L)
            {
                writer.Write((char)('0' + fraction / Tenths));
            }
            else
            {
                writer.WriteTwoDigits((int)fraction);
            }
        }

        writer.Write('s');
        return writer.Complete(out charsWritten);
    }

    public static bool TryParse(ReadOnlySpan<char> text, out int seconds)
    {
        seconds = 0;

        if (text.IndexOf(':') >= 0)
        {
            return TryParseDigital(text, out seconds);
        }

        var space = text.IndexOf(' ');

        if (space < 0)
        {
            return TryParseUnit(text, out var unit, out var value) && TryCombine(value, unit, 0, '\0', out seconds);
        }

        if (!TryParseUnit(text.Slice(0, space), out var majorUnit, out var major) || !TryParseUnit(text.Slice(space + 1), out var minorUnit, out var minor) || !IsAdjacent(majorUnit, minorUnit))
        {
            return false;
        }

        return TryCombine(major, majorUnit, minor, minorUnit, out seconds);
    }

    public static bool TryParseSeconds(ReadOnlySpan<char> text, out double seconds)
    {
        seconds = 0d;

        if (text.Length < 2 || text[text.Length - 1] != 's')
        {
            return false;
        }

        var number = text.Slice(0, text.Length - 1);

        for (var i = 0; i < number.Length; i++)
        {
            if ((number[i] < '0' || number[i] > '9') && number[i] != '.')
            {
                return false;
            }
        }

        return double.TryParse(number, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out seconds);
    }

    private static bool TryParseDigital(ReadOnlySpan<char> text, out int seconds)
    {
        seconds = 0;

        if (text.Length != 5 && text.Length != 8)
        {
            return false;
        }

        var total = 0;

        for (var i = 0; i < text.Length; i += 3)
        {
            if (i > 0 && text[i - 1] != ':')
            {
                return false;
            }

            if (!TryParseTwoDigits(text.Slice(i, 2), out var part) || (i > 0 && part >= Minute))
            {
                return false;
            }

            total = total * Minute + part;
        }

        seconds = total;
        return true;
    }

    private static bool TryParseTwoDigits(ReadOnlySpan<char> text, out int value)
    {
        value = 0;

        if (text[0] < '0' || text[0] > '9' || text[1] < '0' || text[1] > '9')
        {
            return false;
        }

        value = (text[0] - '0') * 10 + (text[1] - '0');
        return true;
    }

    private static bool TryParseUnit(ReadOnlySpan<char> text, out char unit, out int value)
    {
        unit = '\0';
        value = 0;

        if (text.Length < 2)
        {
            return false;
        }

        unit = text[text.Length - 1];

        if (unit != 'd' && unit != 'h' && unit != 'm' && unit != 's')
        {
            return false;
        }

        var number = text.Slice(0, text.Length - 1);

        for (var i = 0; i < number.Length; i++)
        {
            if (number[i] < '0' || number[i] > '9')
            {
                return false;
            }
        }

        return int.TryParse(number, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out value);
    }

    private static bool IsAdjacent(char major, char minor)
    {
        return (major == 'd' && minor == 'h') || (major == 'h' && minor == 'm') || (major == 'm' && minor == 's');
    }

    private static bool TryCombine(int major, char majorUnit, int minor, char minorUnit, out int seconds)
    {
        var total = (long)major * GetUnitSeconds(majorUnit) + (long)minor * GetUnitSeconds(minorUnit);
        seconds = total > int.MaxValue ? 0 : (int)total;
        return total <= int.MaxValue;
    }

    private static int GetUnitSeconds(char unit)
    {
        return unit switch
        {
            'd' => Day,
            'h' => Hour,
            'm' => Minute,
            's' => 1,
            _ => 0
        };
    }

    private static void WriteDigital(ref FormatWriter writer, int seconds)
    {
        if (seconds >= Hour)
        {
            writer.WriteTwoDigits(seconds / Hour);
            writer.Write(':');
        }

        writer.WriteTwoDigits(seconds % Hour / Minute);
        writer.Write(':');
        writer.WriteTwoDigits(seconds % Minute);
    }

    private static void WriteUnits(ref FormatWriter writer, int major, char majorUnit, int minor, char minorUnit)
    {
        writer.Write(major);
        writer.Write(majorUnit);

        if (minor > 0)
        {
            writer.Write(' ');
            writer.Write(minor);
            writer.Write(minorUnit);
        }
    }

    private static int ToSeconds(double seconds)
    {
        if (double.IsNaN(seconds) || seconds <= 0d)
        {
            return 0;
        }

        return seconds >= int.MaxValue ? int.MaxValue : (int)seconds;
    }
}
