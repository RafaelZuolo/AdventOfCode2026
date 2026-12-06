using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day05Tests
{
    [Fact]
    public void Part1_1()
    {
        var input = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

        var output = new Day05().SolvePart1(input);

        output.Should().Be("4268");
    }

    [Fact]
    public void Part2()
    {
        var input = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

        var output = new Day05().SolvePart2(input);

        output.Should().Be("35332647");
    }
}
