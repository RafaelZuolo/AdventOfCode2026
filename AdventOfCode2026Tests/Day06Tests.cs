using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day06Tests
{
    [Fact]
    public void Part1()
    {
        var input =
@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3";

        var output = new Day06().SolvePart1(input);

        output.Should().Be("6");
    }

    [Fact]
    public void Part2()
    {
        var input =
@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3";

        var output = new Day06().SolvePart2(input);

        output.Should().Be("6");
    }
}
