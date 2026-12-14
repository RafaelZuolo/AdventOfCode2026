using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day09 : IDay
{
    public string SolvePart1(string input)
    {
        var initialMap = input.ParseAsCharMatrix();
        var augmentedMap = new char[initialMap.Length + 2][];

        for (var i = 0; i < augmentedMap.Length; i++)
        {
            augmentedMap[i] = new char[initialMap[0].Length + 2];
        }

        for (var i = 1; i < initialMap.Length + 1; i++)
        {
            augmentedMap[i][0] = '#';
            augmentedMap[i][initialMap[i - 1].Length + 1] = '#';
            for (var j = 1; j < initialMap[i - 1].Length + 1; j++)
            {
                augmentedMap[i][j] = initialMap[i - 1][j - 1];
            }
        }

        for (var j = 0; j < augmentedMap.Length; j++)
        {
            augmentedMap[0][j] = '#';
            augmentedMap[augmentedMap.Length - 1][j] = '#';
        }

        LinkedList<(int X, int Y)> testSpots = [];
        for (var i = 0; i < augmentedMap.Length; i++)
        {
            for (var j = 0; j < augmentedMap[i].Length; j++)
            {
                if (augmentedMap[i][j] != '.')
                {
                    continue;
                }

                testSpots.AddLast((j, i));
            }
        }

        var foo = augmentedMap.MatrixToString();
        while (testSpots.Count > 0)
        {
            var (X, Y) = testSpots.PopFirst();
            if (augmentedMap[Y][X] != '.')
            {
                continue;
            }

            if (TryAllTraces(augmentedMap, X, Y))
            {
                testSpots.AddLast((X - 1, Y));
                testSpots.AddLast((X + 1, Y));
                testSpots.AddLast((X, Y - 1));
                testSpots.AddLast((X, Y + 1));
            }

            foo = augmentedMap.MatrixToString();
        }

        var totalCost = 0L;

        for (var i = 0; i < augmentedMap.Length; i++)
        {
            for (var j = 0; j < augmentedMap[i].Length; j++)
            {
                var traceCost = augmentedMap[i][j] switch
                {
                    '|' => 2L,
                    '-' => 3L,
                    'F' => 5L,
                    '7' => 7L,
                    'L' => 11L,
                    'J' => 13L,
                    _ => 0,
                };

                totalCost += traceCost * (1L + ((j - 1) * 1000L) + (i - 1L));
            }
        }

        return totalCost.ToString();
    }

    public string SolvePart2(string input)
    {
        return "Not implemented";
    }

    private bool TryAllTraces(char[][] augmentedMap, int X, int Y)
    {
        // -
        if ((IsUpBlocked(augmentedMap, X, Y) && IsDownBlocked(augmentedMap, X, Y))
            || (IsLeftConnect(augmentedMap, X, Y) && IsRightConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = '-';
            return true;
        }
        // |
        if ((IsLeftBlocked(augmentedMap, X, Y) && IsRightBlocked(augmentedMap, X, Y))
            || (IsUpConnect(augmentedMap, X, Y) && IsDownConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = '|';
            return true;
        }
        // F
        if ((IsUpBlocked(augmentedMap, X, Y) && IsLeftBlocked(augmentedMap, X, Y))
         || (IsDownConnect(augmentedMap, X, Y) && IsRightConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = 'F';
            return true;
        }
        // L
        if ((IsLeftBlocked(augmentedMap, X, Y) && IsDownBlocked(augmentedMap, X, Y))
         || (IsUpConnect(augmentedMap, X, Y) && IsRightConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = 'L';
            return true;
        }
        // 7
        if ((IsUpBlocked(augmentedMap, X, Y) && IsRightBlocked(augmentedMap, X, Y))
         || (IsLeftConnect(augmentedMap, X, Y) && IsDownConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = '7';
            return true;
        }
        // J
        if ((IsRightBlocked(augmentedMap, X, Y) && IsDownBlocked(augmentedMap, X, Y))
         || (IsLeftConnect(augmentedMap, X, Y) && IsUpConnect(augmentedMap, X, Y)))
        {
            augmentedMap[Y][X] = 'J';
            return true;
        }

        return false;
    }

    private bool IsUpConnect(char[][] augmentedMap, int X, int Y) => augmentedMap[Y - 1][X] is 'F' or '7' or '|';
    private bool IsDownConnect(char[][] augmentedMap, int X, int Y) => augmentedMap[Y + 1][X] is 'J' or 'L' or '|';
    private bool IsLeftConnect(char[][] augmentedMap, int X, int Y) => augmentedMap[Y][X - 1] is 'F' or 'L' or '-';
    private bool IsRightConnect(char[][] augmentedMap, int X, int Y) => augmentedMap[Y][X + 1] is 'J' or '7' or '-';

    private bool IsUpBlocked(char[][] augmentedMap, int X, int Y) => augmentedMap[Y - 1][X] is '#' or 'J' or 'L' or '-';
    private bool IsDownBlocked(char[][] augmentedMap, int X, int Y) => augmentedMap[Y + 1][X] is '#' or 'F' or '7' or '-';
    private bool IsLeftBlocked(char[][] augmentedMap, int X, int Y) => augmentedMap[Y][X - 1] is '#' or 'J' or '7' or '|';
    private bool IsRightBlocked(char[][] augmentedMap, int X, int Y) => augmentedMap[Y][X + 1] is '#' or 'F' or 'L' or '|';
}
