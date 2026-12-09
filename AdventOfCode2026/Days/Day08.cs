using AdventOfCode2026.Utils;
using System.Text;

namespace AdventOfCode2026.Days;

public class Day08 : IDay
{
    public string SolvePart1(string input)
    {
        var lines = input.ParseLines();
        var seed = lines[0].Split(' ')[1];
        var passwordStart = int.Parse(lines[1].Split(' ')[2]) - 1;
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

        return new string(generated.Slice(passwordStart, passwordLength).ToArray());
    }

    public string SolvePart2(string input)
    {
        var lines = input.ParseLines();
        var seed = lines[0].Split(' ')[1];
        var seedLength = (long)seed.Length;
        var passwordStart = long.Parse(lines[1].Split(' ')[2]) - 1 + 100000000000000L;
        var passwordLength = long.Parse(lines[2].Split(' ')[2]);

        var passwordBuilder = new StringBuilder();
        for (var i = 0; i < passwordLength; i++)
        {
            var currentPosition = passwordStart + i;
            var step = FindStepThatCoverThisPosition(currentPosition, seedLength);
            while (currentPosition >= seedLength)
            {
                var stepSize = step * (step + 1) / 2;
                var relativePosition = stepSize - currentPosition + seedLength - 1;
                currentPosition = step - 1 + relativePosition;
                step = FindStepThatCoverThisPosition(currentPosition, seedLength);
            }

            passwordBuilder.Append(seed[(int)currentPosition]);
        }

        return passwordBuilder.ToString();
    }

    private static long FindStepThatCoverThisPosition(long currentPosition, long seedLength)
    {
        return (long)((1 + Math.Sqrt(1 + (8 * (currentPosition - seedLength)))) / 2);
    }
}
