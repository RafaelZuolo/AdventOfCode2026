using AdventOfCode2026.Utils;
using System.Collections;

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
        var finalResult = 2026L;
        var codeLines = input.ParseLines().Select(CodeLine.Parse).ToList();

        ClosedIntervalCollection preImage = new()
        {
            new ClosedInterval(finalResult, finalResult)
        };
        for (var i = codeLines.Count - 1; i >= 0; i--)
        {
            preImage = codeLines[i].PreImage(preImage);
        }

        var total = 0L;
        foreach (var item in preImage)
        {
            total += item.High - item.Low + 1;
        }

        return total.ToString();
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

        public ClosedIntervalCollection PreImage(ClosedIntervalCollection image)
        {
            if (image.Count == 0)
            {
                throw new Exception("impossible");
            }

            Func<ClosedInterval, ClosedInterval> operation = Operation is Operation.Sum
                ? (ClosedInterval result) => new ClosedInterval(result.Low - OperationConstant, result.High - OperationConstant)
                : (ClosedInterval result) => new ClosedInterval(OperationConstant - result.High, OperationConstant - result.Low);

            if (Conditional is null)
            {
                var nextCollection = new ClosedIntervalCollection();
                foreach (var interval in image)
                {
                    nextCollection.Add(operation(interval));
                }

                return nextCollection;
            }

            Func<long, bool> condition = Conditional is Condition.Higher
                ? (long result) => result > ConditionalConstant
                : (long result) => result < ConditionalConstant;

            ClosedIntervalCollection preImage = new();
            foreach (var result in image)
            {
                var domain = operation(result);
                if (Conditional is Condition.Higher)
                {
                    if (!condition(result.High))
                    {
                        preImage.Add(result);
                    }
                    else if (!condition(result.Low))
                    {
                        preImage.Add(new ClosedInterval(result.Low, ConditionalConstant!.Value));
                    }

                    if (condition(domain.High))
                    {
                        var newLow = Math.Max(ConditionalConstant!.Value, domain.Low);
                        preImage.Add(new ClosedInterval(newLow, domain.High));
                    }
                }
                else
                {
                    if (!condition(result.Low))
                    {
                        preImage.Add(result);
                    }
                    else if (!condition(result.High))
                    {
                        preImage.Add(new ClosedInterval(ConditionalConstant!.Value, result.High));
                    }

                    if (condition(domain.Low))
                    {
                        var newHigh = Math.Min(ConditionalConstant!.Value, domain.High);
                        preImage.Add(new ClosedInterval(domain.Low, newHigh));
                    }
                }
            }

            return preImage;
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

    private class ClosedInterval : IEquatable<ClosedInterval>
    {
        public long Low { get; private set; }
        public long High { get; private set; }

        public ClosedInterval(long low, long high)
        {
            if (high < low)
            {
                throw new Exception("High must be >= than Low");
            }

            Low = low;
            High = high;
        }

        public bool Intersect(ClosedInterval other)
        {
            return (Low <= other.Low && other.Low <= High + 1)
                || (Low <= other.High + 1 && other.High <= High)
                || (other.Low <= Low && Low <= other.High + 1)
                || (other.Low <= High + 1 && High <= other.High);
        }

        public bool TryMerge(ClosedInterval other)
        {
            if (!Intersect(other))
            {
                return false;
            }
            Low = Math.Min(Low, other.Low);
            High = Math.Max(High, other.High);

            return true;
        }

        public bool Equals(ClosedInterval? other)
        {
            if (other is null) return false;

            return Low == other.Low && High == other.High;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ClosedInterval);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Low, High);
        }
    }

    private class ClosedIntervalCollection : IEnumerable<ClosedInterval>
    {
        private readonly HashSet<ClosedInterval> closedIntervals = [];

        public void Add(ClosedInterval addedInterval)
        {
            foreach (var interval in closedIntervals)
            {
                if (interval.TryMerge(addedInterval))
                {
                    return;
                }
            }

            closedIntervals.Add(addedInterval);
        }

        public IEnumerator<ClosedInterval> GetEnumerator()
        {
            return closedIntervals.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count => closedIntervals.Count;
    }

}
