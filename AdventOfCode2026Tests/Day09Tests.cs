using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day09Tests
{
    [Fact]
    public void Part1()
    {
        var input =
@"...#..
......
F...F.
L..7..
......
...#..";

        var output = new Day09().SolvePart1(input);

        output.Should().Be("290521");
    }

    [Fact]
    public void Part2()
    {
        var input =
@"...#..
......
F...F.
L..7..
......
...#..";

        var output = new Day09().SolvePart2(input);

        output.Should().Be("662985");
    }
}
