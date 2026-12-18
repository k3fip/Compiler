using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserStatementsTest
{
    [Fact]
    public void Allows_empty_main()
    {
        Assert.Empty(ParserRunner.Parse("proc main() {}"));
    }

    [Fact]
    public void Preserves_values_and_positions_in_source_order()
    {
        const string source = "proc main() { print(7 + 3); 9; }";
        Instruction[] expected =
        [
            new(Operation.Push, 20, 7),
            new(Operation.Push, 24, 3),
            new(Operation.Add, 22),
            new(Operation.Print, 14),
            new(Operation.Push, 28, 9),
            new(Operation.Discard, 29),
        ];

        Assert.Equal(expected, ParserRunner.Parse(source));
    }

    [Fact]
    public void Emits_read_commands_without_requesting_input()
    {
        const string source = "proc main() { readInt(); print(readInt()); }";
        Instruction[] expected =
        [
            new(Operation.Read, 14),
            new(Operation.Discard, 23),
            new(Operation.Read, 31),
            new(Operation.Print, 25),
        ];

        Assert.Equal(expected, ParserRunner.Parse(source));
    }
}