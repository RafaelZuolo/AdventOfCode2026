using AdventOfCode2026.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode2026Tests;

public class Day11Tests
{
    [Fact]
    public void Part1()
    {
        var input =
@"acc = acc + 48 if acc < 460
acc = 1538 - acc
acc = 2109 - acc if acc > 1055
acc = acc + 513
acc = acc + -8 if acc > 1554
acc = 3937 - acc
acc = 4773 - acc if acc > 2385
acc = acc + 1 if acc > 2380
acc = 4765 - acc if acc < 2382
acc = acc + -1 if acc < 2384
acc = 4769 - acc if acc < 2385
acc = acc + -359";

        var output = new Day11().SolvePart1(input);

        output.Should().Be("3545");
    }

    [Fact]
    public void Part2()
    {
        var input =
@"acc = acc + 48 if acc < 460
acc = 1538 - acc
acc = 2109 - acc if acc > 1055
acc = acc + 513
acc = acc + -8 if acc > 1554
acc = 3937 - acc
acc = 4773 - acc if acc > 2385
acc = acc + 1 if acc > 2380
acc = 4765 - acc if acc < 2382
acc = acc + -1 if acc < 2384
acc = 4769 - acc if acc < 2385
acc = acc + -359";

        var output = new Day11().SolvePart2(input);

        output.Should().Be("40");
    }
}
