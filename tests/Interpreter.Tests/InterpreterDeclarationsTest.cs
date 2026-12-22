using Interpreter.Tests.Helpers;

using Xunit;

namespace Interpreter.Tests;

public class InterpreterDeclarationsTest
{
    public static TheoryData<string> InvalidSyntaxCases()
    {
        return new TheoryData<string>
        {
            { "proc main(x: int) {}" },
            { "func main(): int { return 1; }" },
            { "proc main() { var x = 1; }" },
            { "proc main() { const n: int; }" },
            { "proc main() { var readInt: int = 0; }" },
            { "proc main() { (x) = 1; }" },
            { "proc main() { x = y = 2; }" },
            { "proc main() { min(2,); }" },
            { "proc p(x) {} proc main() {}" },
            { "func f() { return 1; } proc main() {}" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidSyntaxCases))]
    public void Rejects_invalid_declarations_and_expressions(string source)
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Syntax error", errors);
    }

    public static TheoryData<string, string> InvalidDeclarationCases()
    {
        return new TheoryData<string, string>
        {
            { "proc main() { print(x); }", "Unknown variable" },
            { "proc main() { x = 1; }", "Unknown variable" },
            { "proc main() { var x: int = x; }", "Unknown variable" },
            { "proc main() { { var x: int = 1; } print(x); }", "Unknown variable" },
            { "proc main() { const n: int = 1; { n = 2; } }", "Cannot assign to constant" },
            { "proc main() { var x: int = 2; const x: int = 3; }", "Duplicate variable" },
            { "proc p(x: int) { var x: int = 1; } proc main() {}", "Duplicate variable" },
            { "proc p(x: int, x: int) {} proc main() {}", "Duplicate variable" },
            { "proc main() { print(1); var x: int = 3; p(); } proc p() { print(x); }", "Unknown variable" },
            { "proc main() { print(1); } proc unused() { missing(); }", "Unknown function" },
            { "proc main() { print(1); } proc f() {} func f(): int { return 1; }", "Duplicate function" },
            { "proc main() {} proc min() {}", "Built-in" },
            { "proc main() { print(p()); } proc p() {}", "Procedure" },
            { "proc main() { var y: int = 2 + p(); } proc p() {}", "Procedure" },
            { "proc main() { min(p()); } proc p() {}", "Procedure" },
            { "proc main() { return 1; }", "Procedure" },
            { "proc main() {} func f(): int { return; }", "return a value" },
            { "proc main() {} func f(): int { 42; }", "return a value" },
            { "proc main() { p(1); } proc p() {}", "argument" },
            { "proc main() { f(); } func f(x: int): int { return x; }", "argument" },
            { "proc main() { min(); }", "argument" },
            { "proc main() { max(); }", "argument" },
            { "proc main() { abs(1, 2); }", "argument" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidDeclarationCases))]
    public void Checks_all_declarations_before_execution(string source, string reason)
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Semantic error at line", errors);
        Assert.Contains(reason, errors);
    }

    [Fact]
    public void Reports_position_of_unknown_variable_before_reading_input()
    {
        const string source = "proc main() { readInt();\n  print(missing); }";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Contains("Semantic error at line 2, column 9", errors);
    }

    [Fact]
    public void Reports_overflow_at_builtin_call()
    {
        const string source = "proc main() {\n  print(abs(-2147483648)); }";

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Equal("Runtime error at line 2, column 9: Integer overflow\n", errors);
    }

    public static TheoryData<string> RecursionCases()
    {
        return new TheoryData<string>
        {
            { "proc main() { main(); }" },
            { "proc repeat() { repeat(); } proc main() { repeat(); }" },
            { "func f(): int { return g(); } func g(): int { return f(); } proc main() { print(f()); }" },
        };
    }

    [Theory]
    [MemberData(nameof(RecursionCases))]
    public void Reports_unbounded_recursion_as_runtime_error(string source)
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(output);
        Assert.Contains("Runtime error", errors);
        Assert.Contains("Call depth", errors);
    }
}