using Interpreter.Tests.Helpers;

using Xunit;

namespace Interpreter.Tests;

public class InterpreterErrorsTest
{
    public static TheoryData<string> InvalidProgramCases()
    {
        return new TheoryData<string>
        {
            { "" },
            { "proc Main() {}" },
            { "proc main(x) {}" },
            { "proc main() {" },
            { "proc main() {} proc main() {}" },
            { "proc main() {} 1;" },
            { "proc main() { ; }" },
            { "proc main() { print(1) }" },
            { "proc main() { print(); }" },
            { "proc main() { print(1, 2); }" },
            { "proc main() { print(print(1)); }" },
            { "proc main() { readInt(2); }" },
            { "proc main() { var x: int; }" },
            { "proc main() { true; }" },
            { "proc main() { 1 + ; }" },
            { "proc main() { 2^^3; }" },
            { "proc main() { 2147483648; }" },
            { "proc main() { -2147483649; }" },
            { "proc main() { -(2147483648); }" },
            { "proc main() { -2147483648^0; }" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidProgramCases))]
    public void Rejects_invalid_programs(string source)
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Syntax error", errors);
    }

    [Fact]
    public void Checks_entire_syntax_before_input_or_output()
    {
        const string source = "proc main() { print(42); readInt();\r\n  print(1 + ); }";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Contains("line 2, column 13", errors);
    }

    [Fact]
    public void Stops_on_lexical_error()
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run("proc main() { print(1); @ }");

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Unexpected character U+0040", errors);
    }

    public static TheoryData<string, string> RuntimeErrorCases()
    {
        return new TheoryData<string, string>
        {
            { "1 / 0", "Division by zero" },
            { "1 % 0", "Division by zero" },
            { "2 ^ -1", "Negative exponent" },
            { "2147483647 + 1", "Integer overflow" },
            { "-2147483648 - 1", "Integer overflow" },
            { "50000 * 50000", "Integer overflow" },
            { "--2147483648", "Integer overflow" },
            { "-2147483648 / -1", "Integer overflow" },
            { "2^31", "Integer overflow" },
        };
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorCases))]
    public void Stops_at_first_runtime_error(string expression, string message)
    {
        string source = $"proc main() {{ print(1); {expression}; print(2); }}";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Equal("1\n", output);
        Assert.StartsWith("Runtime error", errors);
        Assert.Contains(message, errors);
    }

    [Fact]
    public void Reports_position_of_failing_operation()
    {
        const string source = "proc main() {\r\n  print(42 / 0);\r\n}";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Equal("Runtime error at line 2, column 12: Division by zero\n", errors);
    }

    [Fact]
    public void Reports_missing_argument()
    {
        (int exitCode, string output, string errors) = InterpreterRunner.RunWithArguments([]);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", errors);
    }

    [Fact]
    public void Reports_missing_file()
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        (int exitCode, string output, string errors) = InterpreterRunner.RunWithArguments([path]);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("I/O error", errors);
    }

    [Fact]
    public void Supports_standard_runtime_exception_constructors()
    {
        InvalidOperationException inner = new();

        Assert.NotEmpty(new RuntimeException().Message);
        Assert.Equal("reason", new RuntimeException("reason").Message);
        Assert.Same(inner, new RuntimeException("reason", inner).InnerException);
    }
}