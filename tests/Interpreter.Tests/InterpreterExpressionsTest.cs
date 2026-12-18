using Interpreter.Tests.Helpers;

using Xunit;

namespace Interpreter.Tests;

public class InterpreterExpressionsTest
{
    public static TheoryData<string, string> IntegerExpressionCases()
    {
        return new TheoryData<string, string>
        {
            { "10 + 7 * (2 * 3 + 4) + 5 + -5", "80" },
            { "10 - 3 - 2", "5" },
            { "20 / 5 / 2", "2" },
            { "17 % 5 * 3", "6" },
            { "2 ^ 3 ^ 2", "512" },
            { "-2^2", "-4" },
            { "(-2)^2", "4" },
            { "--+007", "7" },
            { "-7 / 2", "-3" },
            { "-7 % 2", "-1" },
            { "7 % -2", "1" },
            { "0 ^ 0", "1" },
            { "(-1) ^ 2147483647", "-1" },
            { "2147483647 ^ 1", "2147483647" },
            { "-0002147483648", "-2147483648" },
            { "(-2)^31", "-2147483648" },
            { "-2147483648 % -1", "0" },
        };
    }

    [Theory]
    [MemberData(nameof(IntegerExpressionCases))]
    public void Evaluates_integer_expressions(string expression, string expected)
    {
        string source = $"proc main() {{ print({expression}); }}";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + "\n", output);
        Assert.Empty(errors);
    }

    [Fact]
    public void Allows_empty_block_and_comments()
    {
        const string source = "# program\r\nproc main() { # print(1);\n} # end";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.Equal(0, exitCode);
        Assert.Empty(output);
        Assert.Empty(errors);
    }
}