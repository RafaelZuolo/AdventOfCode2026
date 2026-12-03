using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day2Tests
{
    private const string input = "obbvb";

    [Fact]
    public void Part1()
    {
        var output = new Day02().SolvePart1(input);

        output.Should().Be("16");
    }

    [Fact]
    public void Part1_1()
    {
        var output = new Day02().SolvePart1("roygbv");

        output.Should().Be("11");
    }

    [Fact]
    public void Part1_2()
    {
        var output = new Day02().SolvePart1("vbgyor");

        output.Should().Be("30");
    }

    [Fact]
    public void Part2_3()
    {
        var output = new Day02().SolvePart2("roygbvroygbvroygbv");

        output.Should().Be("103");
    }
}
