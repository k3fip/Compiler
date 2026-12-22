using Lexing;

using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserErrorsTest
{
    public static TheoryData<string, string> SyntaxErrorCases()
    {
        return new TheoryData<string, string>
        {
            { "", "Expected 'proc'" },
            { "proc Main() {}", "Expected 'main'" },
            { "proc main(x) {}", "Expected ':'" },
            { "proc main(x: int) {}", "Expected 'proc main()'" },
            { "func main(): int { return 1; }", "Expected 'proc main()'" },
            { "proc main() 1;", "Expected '{'" },
            { "proc main() {", "Expected '}'" },
            { "proc main() {} proc main() {}", "Duplicate 'main'" },
            { "proc main() {} 1;", "Expected end of file" },
            { "proc main() { 1 }", "Expected ';'" },
            { "proc main() { print 1; }", "Expected '('" },
            { "proc main() { print(); }", "Expected an integer" },
            { "proc main() { readInt(1); }", "Expected ')'" },
            { "proc main() { 1 + ; }", "Expected an integer" },
            { "proc main() { 2^^3; }", "Expected an integer" },
            { "proc main() { (1 + 2; }", "Expected ')'" },
            { "proc main() { var x = 1; }", "Expected ':'" },
            { "proc main() { const n: int; }", "Expected '='" },
            { "proc main() { var x: string = 1; }", "Expected 'int'" },
            { "proc main() { x + 1 = 2; }", "Expected a variable" },
            { "proc main() { (x) = 2; }", "Expected a variable" },
            { "proc main() { x = y = 1; }", "Expected ';'" },
            { "proc main() { f(1,); }", "Expected an integer" },
            { "proc main() { var print: int = 1; }", "Expected an identifier" },
            { "proc readInt() {} proc main() {}", "Expected an identifier" },
            { "proc f(x: int,) {} proc main() {}", "Expected an identifier" },
            { "func f() { return 2; } proc main() {}", "Expected ':'" },
            { "proc main() { 2147483648; }", "Integer literal out of range" },
            { "proc main() { -2147483649; }", "Integer literal out of range" },
            { "proc main() { -2147483648^0; }", "Integer literal out of range" },
        };
    }

    [Theory]
    [MemberData(nameof(SyntaxErrorCases))]
    public void Reports_syntax_error(string source, string reason)
    {
        SyntaxException error = Assert.Throws<SyntaxException>(() => ParserRunner.Parse(source));

        Assert.Contains(reason, error.Message);
    }

    public static TheoryData<string, int> ErrorLocationCases()
    {
        return new TheoryData<string, int>
        {
            { "proc main() {\n  print(1 + ); }", 13 },
            { "proc main() {\r\n  1 }", 5 },
            { "proc main() {\r  -2147483648^2; }", 4 },
        };
    }

    [Theory]
    [MemberData(nameof(ErrorLocationCases))]
    public void Reports_position_of_invalid_token(string source, int column)
    {
        SyntaxException error = Assert.Throws<SyntaxException>(() => ParserRunner.Parse(source));

        Assert.Equal((2, column), (error.Line, error.Column));
    }

    [Fact]
    public void Preserves_lexical_exception()
    {
        Assert.Throws<LexicalException>(() => ParserRunner.Parse("proc main() { @ }"));
    }

    [Fact]
    public void Supports_standard_syntax_exception_constructors()
    {
        InvalidOperationException inner = new();

        Assert.NotEmpty(new SyntaxException().Message);
        Assert.Equal("reason", new SyntaxException("reason").Message);
        Assert.Same(inner, new SyntaxException("reason", inner).InnerException);
    }
}