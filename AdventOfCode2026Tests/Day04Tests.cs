using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day04Tests
{
    [Fact]
    public void Part1_1()
    {
        var input =
@"rgbrgbrgbr";
        var output = new Day04().SolvePart1(input);

        output.Should().Be("3");
    }

    [Fact]
    public void Part1_2()
    {
        var input =
@"?rv";
        var output = new Day04().SolvePart1(input);

        output.Should().Be("2");
    }

    [Fact]
    public void Part1_3()
    {
        var input =
@"o??v???y";
        var output = new Day04().SolvePart1(input);

        output.Should().Be("5");
    }

    [Fact]
    public void Part1_total()
    {
        var input =
@"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???";
        var output = new Day04().SolvePart1(input);

        output.Should().Be("16");
    }

    [Fact]
    public void Part2()
    {
        var input =
@"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";
        var output = new Day04().SolvePart2(input);

        output.Should().Be("16");
    }
}
