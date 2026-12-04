using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day04 : IDay
{
    public string SolvePart1(string input)
    {
        const char joker = '?';

        var lines = input.ParseLines();
        var totalCost = 0L;
        foreach (var line in lines)
        {
            var length = line.Length;
            for (var numberOfGroupsGuess = 1; numberOfGroupsGuess <= length; numberOfGroupsGuess++)
            {
                var wasSuccessfull = true;
                var colorsByGroupNumber = ResetGroups(length);
                for (var i = 0; i < length; i++)
                {
                    var color = line[i];
                    if (color == joker)
                    {
                        continue;
                    }

                    var group = colorsByGroupNumber[(i % numberOfGroupsGuess) + 1];
                    if (group.Count == 0)
                    {
                        group.Add(color);
                        continue;
                    }
                    if (group.Contains(color))
                    {
                        continue;
                    }
                    wasSuccessfull = false;
                    break;
                }
                if (wasSuccessfull)
                {
                    totalCost += numberOfGroupsGuess;
                    break;
                }
            }
        }

        return totalCost.ToString();
    }

    private Dictionary<int, HashSet<char>> ResetGroups(int length)
    {
        Dictionary<int, HashSet<char>> colorsByGroupNumber = new();
        for (var i = 1; i <= length; i++)
        {
            colorsByGroupNumber.Add(i, []);
        }

        return colorsByGroupNumber;
    }

    public string SolvePart2(string input)
    {
        const char joker = '?';

        var lines = input.ParseLines();
        var line = string.Concat(lines);
        var totalCost = 0L;
        var length = line.Length;
        for (var numberOfGroupsGuess = 1; numberOfGroupsGuess <= length; numberOfGroupsGuess++)
        {
            var wasSuccessfull = true;
            var colorsByGroupNumber = ResetGroups(length);
            for (var i = 0; i < length; i++)
            {
                var color = line[i];
                if (color == joker)
                {
                    continue;
                }

                var group = colorsByGroupNumber[(i % numberOfGroupsGuess) + 1];
                if (group.Count == 0)
                {
                    group.Add(color);
                    continue;
                }
                if (group.Contains(color))
                {
                    continue;
                }
                wasSuccessfull = false;
                break;
            }
            if (wasSuccessfull)
            {
                totalCost = numberOfGroupsGuess;
                break;
            }
        }

        return totalCost.ToString();
    }
}
