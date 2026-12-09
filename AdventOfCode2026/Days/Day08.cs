namespace AdventOfCode2026.Days;

public class Day08 : IDay
{
    public string SolvePart1(string input)
    {
        var lines = input.ParseLines();
        var seed = lines[0].Split(' ')[1];
        var passwordStart = int.Parse(lines[1].Split(' ')[2]);
        var passwordLength = int.Parse(lines[2].Split(' ')[2]);

        var generated = seed.ToList();
        var currentLengthToIncrease = 1;

        while (generated.Count < passwordStart + passwordLength)
        {
            var firstAdress = currentLengthToIncrease - 1;
            var lastAdress = 2 * currentLengthToIncrease - 2;
            for (var i = lastAdress; i >= firstAdress; i--)
            {
                generated.Add(generated[i]);
            }
            currentLengthToIncrease++;
        }

        return new string(generated.Slice(passwordStart - 1, passwordLength).ToArray());
    }

    public string SolvePart2(string input)
    {
        return "Not implemented";
    }
}
