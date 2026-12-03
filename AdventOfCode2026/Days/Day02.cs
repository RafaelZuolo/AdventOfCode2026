using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day02 : IDay
{
    private static readonly Dictionary<(char, char), long> distances = new()
    {
        { ('r','o'), 1 },
        { ('r','y'), 2 },
        { ('r','g'), 3 },
        { ('r','b'), 4 },
        { ('r','v'), 5 },
        { ('r','r'), 6 },

        { ('o','r'), 5 },
        { ('o','y'), 1 },
        { ('o','g'), 2 },
        { ('o','b'), 3 },
        { ('o','v'), 4 },
        { ('o','o'), 6 },

        { ('y','o'), 5 },
        { ('y','r'), 4 },
        { ('y','g'), 1 },
        { ('y','b'), 2 },
        { ('y','v'), 3 },
        { ('y','y'), 6 },

        { ('g','o'), 4 },
        { ('g','y'), 5 },
        { ('g','r'), 3 },
        { ('g','b'), 1 },
        { ('g','v'), 2 },
        { ('g','g'), 6 },

        { ('b','o'), 3 },
        { ('b','y'), 4 },
        { ('b','g'), 5 },
        { ('b','r'), 2 },
        { ('b','v'), 1 },
        { ('b','b'), 6 },

        { ('v','o'), 2 },
        { ('v','y'), 3 },
        { ('v','g'), 4 },
        { ('v','b'), 5 },
        { ('v','r'), 1 },
        { ('v','v'), 6 },
    };

    public string SolvePart1(string input)
    {
        var line = input.ParseLines().First();
        var currentPos = 'r';
        var totalDist = 0L;
        foreach (var nextPos in line)
        {
            totalDist += distances[(currentPos, nextPos)];
            currentPos = nextPos;
        }

        return totalDist.ToString();
    }

    public string SolvePart2(string input)
    {
        var line = input.ParseLines().First();
        var (rCount, vCount, bCount, gCount, yCount, oCount) = (-1L, -1L, -1L, -1L, -1L, -1L);

        foreach (var nextPos in line)
        {
            switch (nextPos)
            {
                case 'r':
                    rCount++; break;
                case 'v':
                    vCount++; break;
                case 'b':
                    bCount++; break;
                case 'g':
                    gCount++; break;
                case 'y':
                    yCount++; break;
                case 'o':
                    oCount++; break;
            }
        }

        var totalDist = ((rCount + vCount + bCount + gCount + yCount + oCount) * 6)
            + distances[('r', 'v')]
            + distances[('v', 'b')]
            + distances[('b', 'g')]
            + distances[('g', 'y')]
            + distances[('y', 'o')]
            + 6;

        return totalDist.ToString();
    }
}
