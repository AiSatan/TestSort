using System.Text;
using Sorter.Core.Format;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class LineFormatTests
{
    [Fact]
    public void Parse_ValidLine_ReturnsNumberAndStringStart()
    {
        var line = "415.Apple"u8.ToArray();

        var parsed = LineFormat.Parse(line);

        Assert.Equal(415, parsed.Number);
        Assert.Equal(4, parsed.StringPartStart);
    }

    [Fact]
    public void Parse_ValidLineWithSpace_SkipsSpaceBeforeString()
    {
        var line = "415. Apple"u8.ToArray();

        var parsed = LineFormat.Parse(line);

        Assert.Equal(415, parsed.Number);
        Assert.Equal(5, parsed.StringPartStart);
    }

    [Fact]
    public void Parse_DoubleSpace_KeepsSecondSpaceInString()
    {
        var line = "1.  Apple"u8.ToArray();

        var parsed = LineFormat.Parse(line);

        Assert.Equal(1, parsed.Number);
        Assert.Equal(3, parsed.StringPartStart);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Apple")]
    [InlineData("1.")]
    [InlineData("1. ")]
    [InlineData("415")]
    [InlineData("99999999999999999999.Apple")]
    public void Parse_InvalidLine_Throws(string line)
    {
        var bytes = Encoding.UTF8.GetBytes(line);

        Assert.Throws<FormatException>(() => LineFormat.Parse(bytes));
    }

    [Fact]
    public void Compare_DifferentStrings_SortsByString()
    {
        var result = LineFormat.Compare("Apple"u8, 10, "Banana"u8, 1);

        Assert.True(result < 0);
    }

    [Fact]
    public void Compare_SameString_SortsByNumberNotLexicographically()
    {
        var result = LineFormat.Compare("Apple"u8, 9, "Apple"u8, 10);

        Assert.True(result < 0);
    }
}
