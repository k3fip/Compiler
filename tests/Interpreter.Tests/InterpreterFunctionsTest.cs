using Interpreter.Tests.Helpers;

using Xunit;

namespace Interpreter.Tests;

public class InterpreterFunctionsTest
{
    [Fact]
    public void Calculates_rectangle_area_from_opposite_corners()
    {
        const string source = """
            proc main() {
                var x: int = readInt();
                var y: int = readInt();
                print(area(x, y, readInt(), readInt()));
            }

            func area(x1: int, y1: int, x2: int, y2: int): int {
                return abs(x2 - x1) * abs(y2 - y1);
            }
            """;

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source, "7\n-2\n1\n3\n");

        Assert.Equal(0, exitCode);
        Assert.Equal("30\n", output);
        Assert.Empty(errors);
    }

    [Fact]
    public void Prints_temperature_range_and_amplitude()
    {
        const string source = """
            proc report(a: int, b: int, c: int, d: int) {
                const low: int = min(a, b, c, d);
                const high: int = max(a, b, c, d);
                print(low);
                print(high);
                print(high - low);
            }

            proc main() {
                report(readInt(), readInt(), readInt(), readInt());
            }
            """;

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source, "5\n-4\n12\n0\n");

        Assert.Equal(0, exitCode);
        Assert.Equal("-4\n12\n16\n", output);
        Assert.Empty(errors);
    }

    public static TheoryData<string, string> ProgramCases()
    {
        return new TheoryData<string, string>
        {
            { "proc main() { var x: int = 3; x = x + 5; print(x); }", "8\n" },
            { "proc main() { const n: int = 2; var N: int = n^3; print(N); }", "8\n" },
            { "proc main() { var x: int = 1; { var x: int = x + 1; print(x); } print(x); }", "2\n1\n" },
            { "proc main() { var x: int = 1; { x = 4; } print(x); }", "4\n" },
            { "func f(): int { return 7; } proc main() { var f: int = 2; print(f * f()); }", "14\n" },
            { "proc p() { print(2); return; print(3); } proc main() { p(); print(4); }", "2\n4\n" },
            { "func f(): int { { return 1; } return 2; } proc main() { print(f()); }", "1\n" },
            { "proc main() { return; print(1); }", "" },
            { "func f(x: int): int { x = x + 1; return x; } proc main() { var x: int = 4; print(f(f(x))); print(x); }", "6\n4\n" },
            { "func f(): int { print(2); return 7; } proc main() { f(); print(5); }", "2\n5\n" },
            { "proc main() { print(min(9)); print(max(-5)); print(abs(-4)); }", "9\n-5\n4\n" },
            { "proc main() { print(min(1, max(4, 9), -2) ^ 2); }", "4\n" },
        };
    }

    [Theory]
    [MemberData(nameof(ProgramCases))]
    public void Runs_program(string source, string expected)
    {
        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected, output);
        Assert.Empty(errors);
    }

    [Fact]
    public void Evaluates_arguments_once_from_left_to_right_before_entering_function()
    {
        const string source = """
            func next(): int {
                var n: int = readInt();
                print(n);
                return n;
            }

            func difference(a: int, b: int): int {
                print(0);
                return a - b;
            }

            proc main() {
                print(difference(next(), next()));
                print(max(next(), next(), next()));
            }
            """;

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source, "9\n2\n3\n1\n5\n");

        Assert.Equal(0, exitCode);
        Assert.Equal("9\n2\n0\n7\n3\n1\n5\n5\n", output);
        Assert.Empty(errors);
    }

    [Fact]
    public void Stops_before_evaluating_remaining_arguments()
    {
        const string source = """
            func next(): int { print(2); return 3; }
            proc main() { print(1); print(max(1 / 0, next())); }
            """;

        (int exitCode, string output, string errors) = InterpreterRunner.Run(source);

        Assert.NotEqual(0, exitCode);
        Assert.Equal("1\n", output);
        Assert.Contains("Division by zero", errors);
    }
}