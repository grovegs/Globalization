namespace GroveGames.Globalization.Tests;

public sealed class RomanNumeralFormatterTests
{
    [Theory]
    [InlineData(0, "")]
    [InlineData(4, "IV")]
    [InlineData(3999, "MMMCMXCIX")]
    public void TryFormat_Value_WritesTheNumeral(int value, string expected)
    {
        Span<char> destination = stackalloc char[16];

        var formatted = RomanNumeralFormatter.TryFormat(value, destination, out var charsWritten);

        Assert.True(formatted);
        Assert.Equal(expected, destination.Slice(0, charsWritten).ToString());
    }

    [Fact]
    public void TryFormat_AfterWarmUp_DoesNotAllocate()
    {
        Span<char> destination = stackalloc char[16];
        RomanNumeralFormatter.TryFormat(3999, destination, out _);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var formatted = RomanNumeralFormatter.TryFormat(3999, destination, out _);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(formatted);
        Assert.Equal(0, allocated);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(9)]
    [InlineData(14)]
    [InlineData(40)]
    [InlineData(90)]
    [InlineData(400)]
    [InlineData(1994)]
    [InlineData(3999)]
    public void TryParse_FormattedNumeral_ReadsTheValue(int value)
    {
        var text = RomanNumeralFormatter.Format(value);

        var parsed = RomanNumeralFormatter.TryParse(text, out var result);

        Assert.True(parsed);
        Assert.Equal(value, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("IIII")]
    [InlineData("IC")]
    [InlineData("VX")]
    [InlineData("xiv")]
    [InlineData("XIVA")]
    public void TryParse_NonCanonicalText_ReturnsFalse(string text)
    {
        var parsed = RomanNumeralFormatter.TryParse(text, out _);

        Assert.False(parsed);
    }

}
