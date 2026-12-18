using Interpreter.Tests.Helpers;

using Xunit;

namespace Interpreter.Tests;

public class InterpreterInputTest
{
    [Fact]
    public void Reads_operands_in_order_and_discards_standalone_results()
    {
        const string source = "proc main() { readInt(); 7; print(readInt() - readInt()); print(readInt()); }";
        const string input = "42\n +10\t\r\n-3\n-2147483648";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source, input);

        Assert.Equal(0, exitCode);
        Assert.Equal("13\n-2147483648\n", output);
        Assert.Empty(errors);
    }

    public static TheoryData<string, string> InvalidInputCases()
    {
        return new TheoryData<string, string>
        {
            { "", "Unexpected end of input" },
            { "\n", "32-bit integer" },
            { "1 2", "32-bit integer" },
            { "2147483648", "32-bit integer" },
            { "9\0", "32-bit integer" },
            { "text", "32-bit integer" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidInputCases))]
    public void Rejects_invalid_input(string input, string message)
    {
        const string source = "proc main() { print(readInt()); }";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source, input);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Contains(message, errors);
    }
}