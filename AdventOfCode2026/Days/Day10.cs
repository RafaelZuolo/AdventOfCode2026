using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day10 : IDay
{
    public string SolvePart1(string input)
    {
        var regions = input.Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(m => m.ParseAsCharMatrix())
            .ToList();

        List<long> regionTotalSteps = [];
        foreach (var region in regions)
        {
            List<(int X, int Y)> robotsStartPositions = [];

            for (var i = 0; i < region.Length; i++)
            {
                for (var j = 0; j < region[i].Length; j++)
                {
                    if (region[i][j] is '@')
                    {
                        robotsStartPositions.Add((i, j));
                    }
                }
            }

            var currentSteps = 0L;
            foreach (var start in robotsStartPositions)
            {
                currentSteps += RunBfsDistances(region, start, 'S');
            }
            regionTotalSteps.Add(currentSteps);
        }

        return regionTotalSteps.Aggregate(1L, (acc, next) => acc * next).ToString();
    }

    public string SolvePart2(string input)
    {
        return "Not implemented";
    }

    private int RunBfsDistances(char[][] map, (int, int) start, char destination)
    {
        var visited = map.SelectMatrix(c => c is '#');
        var currentDistancesByAdress = new Dictionary<(int, int), int>() { { start, 0 } };
        var minDistancesByAdress = new Dictionary<(int, int), int>();

        var frontier = new LinkedList<(int X, int Y)>();
        frontier.AddLast(start);

        while (frontier.Count > 0)
        {
            var currentAdress = frontier.PopFirst();
            var currentDistance = currentDistancesByAdress[currentAdress];
            minDistancesByAdress.Add(currentAdress, currentDistance);

            if (map[currentAdress.X][currentAdress.Y] == destination)
            {
                return currentDistance;
            }

            var (X, Y) = currentAdress;
            foreach (var nextStep in new (int X, int Y)[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                var nextX = X + nextStep.X;
                var nextY = Y + nextStep.Y;
                if (minDistancesByAdress.ContainsKey((nextX, nextY)) || map[nextX][nextY] is '#')
                {
                    continue;
                }

                if (currentDistancesByAdress.TryGetValue((nextX, nextY), out var distance))
                {
                    currentDistancesByAdress[(nextX, nextY)] = Math.Min(distance, currentDistance + 1);
                }
                else
                {
                    currentDistancesByAdress.Add((nextX, nextY), currentDistance + 1);
                    frontier.AddLast((nextX, nextY));
                }

            }
        }

        return -1;
    }
}
