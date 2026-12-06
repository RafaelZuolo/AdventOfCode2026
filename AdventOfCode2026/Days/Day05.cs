namespace AdventOfCode2026.Days;

public class Day05 : IDay
{
    public string SolvePart1(string input)
    {
        var buttons = input.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseButton)
            .ToList();

        var singleButtonPresses = buttons.Select(b => b.WhenPressed("0")).ToHashSet();
        var secondButtonPresses = singleButtonPresses.SelectMany(value => buttons.Select(b => b.WhenPressed(value))).ToHashSet();
        var thirdButtonPresses = secondButtonPresses.SelectMany(value => buttons.Select(b => b.WhenPressed(value))).ToHashSet();

        var allValues = new HashSet<string> { "0" };
        allValues.UnionWith(singleButtonPresses);
        allValues.UnionWith(secondButtonPresses);
        allValues.UnionWith(thirdButtonPresses);

        return allValues.Sum(long.Parse).ToString();
    }

    private static Button ParseButton(string buttonLabel) => buttonLabel switch
    {
        var label when label.Length == 3 => new Button(ButtonType.Append, label[1].ToString()),
        var label when label.Contains('*') => new Button(ButtonType.Multiply, label[2].ToString()),
        var label when label.Contains('/') => new Button(ButtonType.Divide, label[2].ToString()),
        var label when label.Contains('>') => new Button(ButtonType.ReplaceDigit, label[1].ToString(), label[4].ToString()),
        "[oct]" => new Button(ButtonType.ToOctal),
        "[bksp]" => new Button(ButtonType.BackSpace),
        _ => throw new ArgumentException($"Unkown label: {buttonLabel} ", nameof(buttonLabel))
    };

    private enum ButtonType
    {
        Append,
        Multiply,
        Divide,
        ReplaceDigit,
        ToOctal,
        BackSpace,
    }

    private record Button(ButtonType Type, string? FirstValue = null, string? SecondValue = null)
    {
        public string WhenPressed(string input) => Type switch
        {
            ButtonType.Append => input == "0" ? FirstValue! : input + FirstValue!,
            ButtonType.Multiply => (long.Parse(input) * long.Parse(FirstValue!)).ToString(),
            ButtonType.Divide => (long.Parse(input) / long.Parse(FirstValue!)).ToString(),
            ButtonType.ReplaceDigit => input.Replace(FirstValue![0], SecondValue![0]),
            ButtonType.ToOctal => Convert.ToString(long.Parse(input), 8),
            ButtonType.BackSpace => input.Length == 1 ? "0" : input[..^1],
            _ => throw new ArgumentException("Unknown ButtonType")
        };

        public string FourDigitSafetyWhenPressed(string input)
        {
            var newValue = WhenPressed(input);

            return newValue.Length > 4 ? input : newValue;
        }
    }

    public string SolvePart2(string input)
    {
        var buttons = input.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseButton)
            .ToList();

        var oldValues = new HashSet<string> { "0" };
        var newValues = new HashSet<string> { "0" };
        var allValues = new HashSet<string> { "0" };
        do
        {
            oldValues = newValues;

            var valuesAfterButtonPresses = oldValues
                .SelectMany(value => buttons.Select(b => b.FourDigitSafetyWhenPressed(value)))
                .ToHashSet();

            newValues = valuesAfterButtonPresses;
            allValues.UnionWith(valuesAfterButtonPresses);
        } while (!oldValues.IsSubsetOf(newValues) || !oldValues.IsSupersetOf(newValues));

        return allValues.Sum(long.Parse).ToString();
    }
}
