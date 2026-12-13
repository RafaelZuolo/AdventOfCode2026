using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day11 : IDay
{
    public string SolvePart1(string input)
    {
        var itemNumber = 2026L;
        var codeLines = input.ParseLines().Select(CodeLine.Parse).ToList();

        var result = codeLines.Aggregate(itemNumber, (acc, codeLine) => codeLine.Compute(acc));

        return result.ToString();
    }

    public string SolvePart2(string input)
    {
        return "Not implemented";
    }

    private class CodeLine
    {
        public required long OperationConstant { get; init; }
        public required Operation Operation { get; init; }
        public long? ConditionalConstant { get; init; }
        public Condition? Conditional { get; init; }

        public static CodeLine Parse(string line)
        {
            var parts = line.Split(' ');
            var operation = parts[3] is "+" ? Operation.Sum : Operation.Sub;
            var operationConstant = operation is Operation.Sum ? long.Parse(parts[4]) : long.Parse(parts[2]);

            long? conditionalConstant = null;
            Condition? conditional = null;
            if (parts.Length > 5)
            {
                conditionalConstant = long.Parse(parts[8]);
                conditional = parts[7] is ">" ? Condition.Higher : Condition.Lower;
            }

            return new CodeLine
            {
                OperationConstant = operationConstant,
                Operation = operation,
                ConditionalConstant = conditionalConstant,
                Conditional = conditional,
            };
        }

        public long Compute(long acc)
        {
            if (Conditional is not null)
            {
                var satisfiesCondition = Conditional is Condition.Higher ? acc > ConditionalConstant : acc < ConditionalConstant;

                if (!satisfiesCondition)
                {
                    return acc;
                }
            }

            return Operation is Operation.Sum ? acc + OperationConstant : OperationConstant - acc;
        }
    }

    private enum Condition
    {
        Higher, Lower,
    }

    private enum Operation
    {
        Sum, Sub,
    }
}
