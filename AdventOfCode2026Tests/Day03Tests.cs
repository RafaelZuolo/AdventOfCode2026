using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day03Tests
{
    [Fact]
    public void Part1()
    {
        var input =
@".##..
.##.#
.....
#.##.
..##.";
        var output = new Day03().SolvePart1(input);

        output.Should().Be("2");
    }

    [Fact]
    public void Part1_1()
    {
        var input =
@"#.#.#
.....
#.#.#
.....
#.#.#";
        var output = new Day03().SolvePart1(input);

        output.Should().Be("5");
    }

    [Fact]
    public void Part1_2()
    {
        var input =
@"#####
#####
#####
#####
#####";
        var output = new Day03().SolvePart1(input);

        output.Should().Be("30");
    }

    [Fact]
    public void Part2()
    {
        var input =
@".#...
....#
.....
#....
...#.";
        var output = new Day03().SolvePart2(input);

        output.Should().Be("1");
    }

    [Fact]
    public void Part2_1()
    {
        var input =
@"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#";
        var output = new Day03().SolvePart2(input);

        output.Should().Be("6");
    }

    [Fact]
    public void Part2_1_1()
    {
        var input =
@"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..";
        var output = new Day03().SolvePart2(input);

        output.Should().Be("6");
    }

    [Fact]
    public void Part2_2()
    {
        var input =
@"#######
#######
#######
#######
#######
#######
#######";
        var output = new Day03().SolvePart2(input);

        output.Should().Be("196");
    }
}
