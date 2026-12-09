using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day08Tests
{
    private const string input =
@"Seed: abcde
Password start: 60
Password length: 8";

    [Fact]
    public void Part1()
    {
        var output = new Day08().SolvePart1(input);

        output.Should().Be("dceacbed");
    }

    [Fact]
    public void Part2()
    {
        var output = new Day08().SolvePart2(input);

        output.Should().Be("edebcaac");
    }
}
