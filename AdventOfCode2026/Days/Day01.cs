namespace AdventOfCode2026.Days;

public class Day01 : IDay
{
    public string SolvePart1(string input)
    {
        var freqById = new Dictionary<long, long>();

        var ids = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(long.Parse)
            .ToList();

        foreach (var id in ids)
        {
            if (freqById.TryGetValue(id, out var freq))
            {
                freqById[id] = freq + 1;
            }
            else
            {
                freqById.Add(id, 1);
            }
        }

        var (first, second, third) = ((0L, 0L), (0L, 0L), (0L, 0L));

        foreach (var pair in freqById)
        {
            if (pair.Value > first.Item2)
            {
                third = second;
                second = first;
                first = (pair.Key, pair.Value);
            }
            else if (pair.Value > second.Item2)
            {
                third = second;
                second = (pair.Key, pair.Value);
            }
            else if (pair.Value > third.Item2)
            {
                third = (pair.Key, pair.Value);
            }
        }

        return (first.Item1 * second.Item1 * third.Item1).ToString();
    }

    public string SolvePart2(string input)
    {
        var freqById = new Dictionary<long, long>();

        var ids = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(long.Parse)
            .ToList();

        foreach (var id in ids)
        {
            if (freqById.TryGetValue(id, out var freq))
            {
                freqById[id] = freq + 1;
            }
            else
            {
                freqById.Add(id, 1);
            }
        }

        var (first, second, third) = ((0L, 9999999L), (0L, 9999999L), (0L, 9999999L));

        foreach (var pair in freqById)
        {
            if (pair.Value < first.Item2)
            {
                third = second;
                second = first;
                first = (pair.Key, pair.Value);
            }
            else if (pair.Value < second.Item2)
            {
                third = second;
                second = (pair.Key, pair.Value);
            }
            else if (pair.Value < third.Item2)
            {
                third = (pair.Key, pair.Value);
            }
        }

        return (first.Item1 * second.Item1 * third.Item1).ToString();
    }
}
