using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day07 : IDay
{
    public string SolvePart1(string input)
    {
        var instructionByLabel = new Dictionary<string, Instruction>();
        _ = input.ParseLines().Where(Instruction.IsAbsolute).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList();
        _ = input.ParseLines().Where(Instruction.IsRelative).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList();
        _ = input.ParseLines().Where(Instruction.IsBetween).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList();

        return instructionByLabel["SHOVEL"].GetPosition(instructionByLabel).ToString();
    }

    private abstract class Instruction(string label)
    {
        public string Label { get; } = label;
        public (long X, long Y)? Position { get; protected set; } = null;
        public (long X, long Y) GetPosition(IDictionary<string, Instruction> instructionByLabel)
        {
            Position ??= DoGetPosition(instructionByLabel);

            return Position.Value;
        }

        protected abstract (long X, long Y) DoGetPosition(IDictionary<string, Instruction> instructionByLabel);

        public static bool IsAbsolute(string line) => line.Split(' ')[2] == "at";
        public static bool IsBetween(string line) => line.Split(' ')[2] == "between";
        public static bool IsRelative(string line) => line.Split(' ')[3] == "from";

        public static Instruction CreateFromLine(string line, IDictionary<string, Instruction> instructionByLabel)
        {
            var parts = line.Split(' ');

            if (parts[2] == "at")
            {
                var coordinade = parts[3].Split(',').Select(long.Parse).ToList();
                var instruction = new AbsolutePositionInstruction(parts[0], coordinade[0], coordinade[1]);
                instructionByLabel.Add(parts[0], instruction);

                return instruction;
            }
            if (parts[2] == "between")
            {
                var instruction = new BetweenPositionInstruction(parts[0], parts[3], parts[5]);
                instructionByLabel.TryAdd(parts[0], instruction);

                return instruction;
            }
            else
            {
                var coordinade = parts[2].Split(',').Select(long.Parse).ToList();
                var instruction = new RelativePositionInstruction(parts[0], coordinade[0], coordinade[1], parts[4]);
                instructionByLabel.TryAdd(parts[0], instruction);

                return instruction;
            }
        }
    }

    private class AbsolutePositionInstruction : Instruction
    {
        public AbsolutePositionInstruction(string label, long x, long y) : base(label)
        {
            Position = (x, y);
        }

        protected override (long, long) DoGetPosition(IDictionary<string, Instruction> _) => Position!.Value;
    }

    private class RelativePositionInstruction(string label, long x, long y, string relativeLabel) : Instruction(label)
    {
        protected override (long, long) DoGetPosition(IDictionary<string, Instruction> instructionByLabel)
        {
            var (relativeX, relativeY) = instructionByLabel[relativeLabel].GetPosition(instructionByLabel);

            return (relativeX + x, relativeY + y);
        }
    }

    private class BetweenPositionInstruction(string label, string startLabel, string endLabel) : Instruction(label)
    {
        protected override (long, long) DoGetPosition(IDictionary<string, Instruction> instructionByLabel)
        {
            var (startX, startY) = instructionByLabel[startLabel].GetPosition(instructionByLabel);
            var (endX, endY) = instructionByLabel[endLabel].GetPosition(instructionByLabel);

            return ((startX + endX) / 2, (startY + endY) / 2);
        }
    }

    public string SolvePart2(string input)
    {
        var instructionByLabel = new Dictionary<string, Instruction>();
        var instructions = input.ParseLines().Where(Instruction.IsAbsolute).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList();
        instructions.AddRange(input.ParseLines().Where(Instruction.IsRelative).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList());
        instructions.AddRange(input.ParseLines().Where(Instruction.IsBetween).Select(l => Instruction.CreateFromLine(l, instructionByLabel)).ToList());

        var positions = instructions.Select(i => i.GetPosition(instructionByLabel));

        return string.Join(Environment.NewLine, positions);
    }
}
