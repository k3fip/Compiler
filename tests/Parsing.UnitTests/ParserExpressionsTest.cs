using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserExpressionsTest
{
    public static TheoryData<string, Operation[]> ExpressionCases()
    {
        return new TheoryData<string, Operation[]>
        {
            { "1 + 2 * 3", [Operation.Push, Operation.Push, Operation.Push, Operation.Multiply, Operation.Add] },
            { "(1 + 2) * 3", [Operation.Push, Operation.Push, Operation.Add, Operation.Push, Operation.Multiply] },
            { "9 - 3 - 1", [Operation.Push, Operation.Push, Operation.Subtract, Operation.Push, Operation.Subtract] },
            { "9 / 3 % 2", [Operation.Push, Operation.Push, Operation.Divide, Operation.Push, Operation.Remainder] },
            { "2 ^ 3 ^ 4", [Operation.Push, Operation.Push, Operation.Push, Operation.Power, Operation.Power] },
            { "-2 ^ 2", [Operation.Push, Operation.Push, Operation.Power, Operation.Negate] },
            { "(-2) ^ 2", [Operation.Push, Operation.Negate, Operation.Push, Operation.Power] },
            { "--+7", [Operation.Push, Operation.Negate, Operation.Negate] },
            { "readInt() - 3", [Operation.Read, Operation.Push, Operation.Subtract] },
            { "1 / 0", [Operation.Push, Operation.Push, Operation.Divide] },
            { "2 ^ -1", [Operation.Push, Operation.Push, Operation.Negate, Operation.Power] },
        };
    }

    [Theory]
    [MemberData(nameof(ExpressionCases))]
    public void Emits_operations_in_postfix_order(string expression, Operation[] expected)
    {
        IReadOnlyList<Instruction> instructions = ParserRunner.Parse($"proc main() {{ {expression}; }}");

        Assert.Equal(expected.Append(Operation.Discard), instructions.Select(instruction => instruction.Operation));
    }

    public static TheoryData<string, int> IntegerCases()
    {
        return new TheoryData<string, int>
        {
            { "0007", 7 },
            { "2147483647", int.MaxValue },
            { "-2147483648", int.MinValue },
            { "-0002147483648", int.MinValue },
        };
    }

    [Theory]
    [MemberData(nameof(IntegerCases))]
    public void Stores_integer_value(string expression, int expected)
    {
        IReadOnlyList<Instruction> instructions = ParserRunner.Parse($"proc main() {{ {expression}; }}");

        Assert.Equal(new Instruction(Operation.Push, 14, expected), instructions[0]);
        Assert.Equal(Operation.Discard, instructions[1].Operation);
        Assert.Equal(2, instructions.Count);
    }
}