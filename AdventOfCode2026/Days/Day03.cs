using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day03 : IDay
{
    public string SolvePart1(string input)
    {
        const char Tree = '#';
        const char Soil = '.';
        var treeGrid = input.ParseAsCharMatrix();
        var X = treeGrid.Length;
        var Y = treeGrid[0].Length;

        var count = 0;
        for (var x = 0; x < X; x++)
        {
            for (var y = 0; y < Y; y++)
            {
                if (treeGrid[x][y] == Soil)
                {
                    continue;
                }

                var maxSide = Math.Min(X - x - 1, Y - y - 1);
                for (var side = 1; side <= maxSide; side++)
                {
                    if (treeGrid[x][y + side] == Tree
                        && treeGrid[x + side][y] == Tree
                        && treeGrid[x + side][y + side] == Tree)
                    {
                        count++;
                    }
                }
            }
        }

        return count.ToString();
    }

    public string SolvePart2(string input)
    {
        const char Tree = '#';
        const char Soil = '.';
        var treeGrid = input.ParseAsCharMatrix();
        var X = treeGrid.Length;
        var Y = treeGrid[0].Length;

        var count = 0;
        for (var x = 0; x < X; x++)
        {
            for (var y = 0; y < Y; y++)
            {
                var maxSide = Math.Min(X - x - 1, Y - y - 1);
                for (var side = 1; side <= maxSide; side++)
                {
                    for (var slant = 0; slant < side; slant++)
                    {
                        if (treeGrid[x + slant][y] == Tree
                            && treeGrid[x][y + side - slant] == Tree
                            && treeGrid[x + side][y + slant] == Tree
                            && treeGrid[x + side - slant][y + side] == Tree)
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count.ToString();
    }
}
