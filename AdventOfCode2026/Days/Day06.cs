using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day06 : IDay
{
    public string SolvePart1(string input)
    {
        var lines = input.ParseLines();

        var adjacencyList = GetGraph(lines);

        var degreeTwoVerticesLabels = adjacencyList.Where(pair => pair.Value.Count == 2).ToList();
        var notVisitedVerticesLabel = adjacencyList.Select(pair => pair.Key).ToHashSet();
        var bfsQueue = new LinkedList<string>();
        foreach (var degreeTwoVertex in degreeTwoVerticesLabels)
        {
            bfsQueue.AddLast(degreeTwoVertex.Key);
        }

        while (notVisitedVerticesLabel.Count > 1)
        {
            var nextVertexLabel = bfsQueue.First!.Value;
            bfsQueue.RemoveFirst();

            if (!notVisitedVerticesLabel.Contains(nextVertexLabel))
            {
                continue;
            }
            notVisitedVerticesLabel.Remove(nextVertexLabel);

            var neighbors = adjacencyList[nextVertexLabel];
            foreach (var unvisitedVertex in neighbors.Where(notVisitedVerticesLabel.Contains))
            {
                bfsQueue.AddLast(unvisitedVertex);
            }
        }

        return notVisitedVerticesLabel.Single();
    }

    private static Dictionary<string, HashSet<string>> GetGraph(string[] lines)
    {
        var adjacencyList = new Dictionary<string, HashSet<string>>();
        foreach (var line in lines)
        {
            var split = line.Split('-');
            var vertex = split[0];
            var adjacentVertices = split[1].Split(',', StringSplitOptions.TrimEntries);
            if (!adjacencyList.TryGetValue(vertex, out var adjacency))
            {
                adjacency = [];
                adjacencyList.Add(vertex, adjacency);
            }
            foreach (var adjacentVertex in adjacentVertices)
            {
                _ = adjacency.Add(adjacentVertex);
                if (!adjacencyList.TryGetValue(adjacentVertex, out var otherAdjacency))
                {
                    otherAdjacency = [];
                    adjacencyList.Add(adjacentVertex, otherAdjacency);
                }
                _ = otherAdjacency.Add(vertex);
            }
        }

        return adjacencyList;
    }

    private int GetDist(string start, string destiny, Dictionary<string, HashSet<string>> adjacencyList)
    {
        var notVisitedVerticesLabel = adjacencyList.Select(pair => pair.Key).ToHashSet();
        var bfsQueue = new LinkedList<(string Parent, string Child)>();
        bfsQueue.AddLast((start, start));

        var distancesByLabel = new Dictionary<string, int>
        {
            { start, 0 }
        };

        while (notVisitedVerticesLabel.Contains(destiny))
        {
            var edge = bfsQueue.First!.Value;
            bfsQueue.RemoveFirst();

            if (!notVisitedVerticesLabel.Contains(edge.Child))
            {
                continue;
            }
            distancesByLabel.TryAdd(edge.Child, distancesByLabel[edge.Parent] + 1);
            notVisitedVerticesLabel.Remove(edge.Child);

            var neighbors = adjacencyList[edge.Child];
            foreach (var unvisitedVertex in neighbors.Where(notVisitedVerticesLabel.Contains))
            {
                bfsQueue.AddLast((edge.Child, unvisitedVertex));
            }
        }

        return distancesByLabel[destiny];
    }

    public string SolvePart2(string input)
    {
        var lines = input.ParseLines();

        var adjacencyList = GetGraph(lines);

        var notVisitedVerticesLabel = adjacencyList.Select(pair => pair.Key).ToHashSet();
        var coordinatesByVertexLabel = new Dictionary<string, (int, int)>();

        var corner = adjacencyList.First(v => v.Value.Count == 2);

        var currentVertexLabel = corner.Key;
        var nextVertexLabel = corner.Value.First();

        var currentXCoord = 0;
        var currentYCoord = 0;
        var direction = 0;

        while (notVisitedVerticesLabel.Count > 0)
        {
            var currentVertexAdjacency = adjacencyList[currentVertexLabel];
            coordinatesByVertexLabel.Add(currentVertexLabel, (currentXCoord, currentYCoord));

            var nextCandidates = adjacencyList[currentVertexLabel].Where(notVisitedVerticesLabel.Contains);
            var nextVertex = nextCandidates.MinBy(v => adjacencyList[v].Count(notVisitedVerticesLabel.Contains));

            notVisitedVerticesLabel.Remove(currentVertexLabel);

            if (nextCandidates.Count() == 1)
            {
                direction = (direction + 1) % 4;
            }
            switch (direction)
            {
                case 0:
                    currentXCoord++;
                    break;
                case 1:
                    currentYCoord++;
                    break;
                case 2:
                    currentXCoord--;
                    break;
                case 3:
                    currentYCoord--;
                    break;
            }

            currentVertexLabel = nextVertex!;
        }

        var oneCoord = coordinatesByVertexLabel["1"];
        var twoCoord = coordinatesByVertexLabel["2"];
        var threeCoord = coordinatesByVertexLabel["3"];
        var objectiveCoord = coordinatesByVertexLabel["2026"];

        var rotationMatrices = new[] {
            new [] { new[] {0, -1}, new[]{1, 0} },
            new [] { new[] {0, 1}, new[]{-1, 0} },
            new [] { new[] {-1, 0}, new[]{0, -1} },
            new [] { new[] {1, 0}, new[]{0, 1} },
        };

        var reflextionMatrices = new[] {
            new [] { new[] {-1, 0}, new[]{0, 1} },
            new [] { new[] {1, 0}, new[]{0, -1} },
            new [] { new[] {1, 0}, new[]{0, 1} },
        };

        var oneXCoord = 47;
        var oneYCoord = 30;

        var twoXCoord = 29;
        var twoYCoord = 59;

        var threeXCoord = 56;
        var threeYCoord = 35;

        foreach (var rotation in rotationMatrices)
        {
            foreach (var reflextion in reflextionMatrices)
            {
                var oneXAfterRotation = oneCoord.Item1 * rotation[0][0] + oneCoord.Item2 * rotation[0][1];
                var oneYAfterRotation = oneCoord.Item1 * rotation[1][0] + oneCoord.Item2 * rotation[1][1];

                var oneXAfterReflextion = oneXAfterRotation * reflextion[0][0] + oneYAfterRotation * reflextion[0][1];
                var oneYAfterReflextion = oneXAfterRotation * reflextion[1][0] + oneYAfterRotation * reflextion[1][1];

                var oneXTranslation = oneXCoord - oneXAfterReflextion;
                var oneYTranslation = oneYCoord - oneYAfterReflextion;

                var twoXAfterRotation = twoCoord.Item1 * rotation[0][0] + twoCoord.Item2 * rotation[0][1];
                var twoYAfterRotation = twoCoord.Item1 * rotation[1][0] + twoCoord.Item2 * rotation[1][1];

                var twoXAfterReflextion = twoXAfterRotation * reflextion[0][0] + twoYAfterRotation * reflextion[0][1];
                var twoYAfterReflextion = twoXAfterRotation * reflextion[1][0] + twoYAfterRotation * reflextion[1][1];

                var twoXTranslation = twoXCoord - twoXAfterReflextion;
                var twoYTranslation = twoYCoord - twoYAfterReflextion;

                var threeXAfterRotation = threeCoord.Item1 * rotation[0][0] + threeCoord.Item2 * rotation[0][1];
                var threeYAfterRotation = threeCoord.Item1 * rotation[1][0] + threeCoord.Item2 * rotation[1][1];

                var threeXAfterReflextion = threeXAfterRotation * reflextion[0][0] + threeYAfterRotation * reflextion[0][1];
                var threeYAfterReflextion = threeXAfterRotation * reflextion[1][0] + threeYAfterRotation * reflextion[1][1];

                var threeXTranslation = threeXCoord - threeXAfterReflextion;
                var threeYTranslation = threeYCoord - threeYAfterReflextion;

                if (oneXTranslation == twoXTranslation && twoXTranslation == threeXTranslation
                    && oneYTranslation == twoYTranslation && twoYTranslation == threeYTranslation)
                {
                    var objectiveXAfterRotation = objectiveCoord.Item1 * rotation[0][0] + objectiveCoord.Item2 * rotation[0][1];
                    var objectiveYAfterRotation = objectiveCoord.Item1 * rotation[1][0] + objectiveCoord.Item2 * rotation[1][1];
                    var objectiveXAfterReflextion = threeXAfterRotation * reflextion[0][0] + threeYAfterRotation * reflextion[0][1];
                    var objectiveYAfterReflextion = threeXAfterRotation * reflextion[1][0] + threeYAfterRotation * reflextion[1][1];

                    var objectiveX = objectiveXAfterReflextion + threeXAfterReflextion;
                    var objectiveY = objectiveYAfterReflextion + threeYAfterReflextion;

                    return $"({objectiveX},{objectiveY})";
                }
            }
        }




        var distToOne = GetDist("1", "2026", adjacencyList);
        var distToTwo = GetDist("2", "2026", adjacencyList);
        var distToThree = GetDist("3", "2026", adjacencyList);

        var allDistOneTuples = new HashSet<(int, int)>();
        var allDistTwoTuples = new HashSet<(int, int)>();
        var allDistThreeTuples = new HashSet<(int, int)>();

        for (var i = 0; i <= distToOne; i++)
        {
            allDistOneTuples.Add((oneXCoord + i, oneYCoord + (distToOne - i)));
            allDistOneTuples.Add((oneXCoord - i, oneYCoord - (distToOne - i)));
            allDistOneTuples.Add((oneXCoord + i, oneYCoord - (distToOne - i)));
            allDistOneTuples.Add((oneXCoord - i, oneYCoord + (distToOne - i)));
        }

        for (var i = 0; i <= distToTwo; i++)
        {
            allDistTwoTuples.Add((twoXCoord + i, twoYCoord + (distToTwo - i)));
            allDistTwoTuples.Add((twoXCoord - i, twoYCoord - (distToTwo - i)));
            allDistTwoTuples.Add((twoXCoord + i, twoYCoord - (distToTwo - i)));
            allDistTwoTuples.Add((twoXCoord - i, twoYCoord + (distToTwo - i)));
        }

        for (var i = 0; i <= distToThree; i++)
        {
            allDistThreeTuples.Add((threeXCoord + i, threeYCoord + (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord + i, threeYCoord + (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord + i, threeYCoord + (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord + i, threeYCoord + (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord - i, threeYCoord - (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord + i, threeYCoord - (distToThree - i)));
            allDistThreeTuples.Add((threeXCoord - i, threeYCoord + (distToThree - i)));
        }
        var intersection = allDistThreeTuples.Select(s => s).ToHashSet();
        intersection.IntersectWith(allDistOneTuples);
        intersection.IntersectWith(allDistTwoTuples);

        var bar = intersection.Where(t => Math.Abs(t.Item1 - 47) + Math.Abs(t.Item2 - 30) != 33).ToList();
        var foo = intersection.Where(t => Math.Abs(t.Item1 - 29) + Math.Abs(t.Item2 - 59) != 14).ToList();
        var faa = intersection.Where(t => Math.Abs(t.Item1 - 56) + Math.Abs(t.Item2 - 35) != 37).ToList();

        return $"Dist to 1: {distToOne}, dist to 2: {distToTwo}, distToThree: {distToThree}";
    }
}
