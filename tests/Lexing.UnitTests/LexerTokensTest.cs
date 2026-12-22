using Lexing.UnitTests.Helpers;

using Xunit;

namespace Lexing.UnitTests;

public class LexerTokensTest
{
    public static TheoryData<string, TokenType> KeywordCases()
    {
        return new TheoryData<string, TokenType>
        {
            { "var", TokenType.Var },
            { "const", TokenType.Const },
            { "record", TokenType.Record },
            { "int", TokenType.IntType },
            { "string", TokenType.StringType },
            { "boolean", TokenType.BooleanType },
            { "func", TokenType.Func },
            { "proc", TokenType.Proc },
            { "return", TokenType.Return },
            { "if", TokenType.If },
            { "else", TokenType.Else },
            { "while", TokenType.While },
            { "true", TokenType.True },
            { "false", TokenType.False },
            { "not", TokenType.Not },
            { "and", TokenType.And },
            { "or", TokenType.Or },
        };
    }

    public static TheoryData<string, TokenType> ArithmeticOperatorCases()
    {
        return new TheoryData<string, TokenType>
        {
            { "+", TokenType.Plus },
            { "-", TokenType.Minus },
            { "*", TokenType.Star },
            { "/", TokenType.Slash },
            { "%", TokenType.Percent },
            { "^", TokenType.Power },
        };
    }

    public static TheoryData<string, TokenType> ComparisonOperatorCases()
    {
        return new TheoryData<string, TokenType>
        {
            { "==", TokenType.Equal },
            { "!=", TokenType.NotEqual },
            { "<", TokenType.Less },
            { "<=", TokenType.LessOrEqual },
            { ">", TokenType.Greater },
            { ">=", TokenType.GreaterOrEqual },
        };
    }

    public static TheoryData<string, TokenType> AssignmentOperatorCases()
    {
        return new TheoryData<string, TokenType>
        {
            { "=", TokenType.Assign },
        };
    }

    public static TheoryData<string, TokenType> DelimiterCases()
    {
        return new TheoryData<string, TokenType>
        {
            { "(", TokenType.LeftParenthesis },
            { ")", TokenType.RightParenthesis },
            { "{", TokenType.LeftBrace },
            { "}", TokenType.RightBrace },
            { "[", TokenType.LeftBracket },
            { "]", TokenType.RightBracket },
            { ".", TokenType.Dot },
            { ":", TokenType.Colon },
            { ",", TokenType.Comma },
            { ";", TokenType.Semicolon },
        };
    }

    [Theory]
    [MemberData(nameof(KeywordCases))]
    [MemberData(nameof(ArithmeticOperatorCases))]
    [MemberData(nameof(ComparisonOperatorCases))]
    [MemberData(nameof(AssignmentOperatorCases))]
    [MemberData(nameof(DelimiterCases))]
    public void Can_read_keywords_operators_and_delimiters(string source, TokenType expected)
    {
        List<(TokenType Type, string Value)> tokens = [(expected, source)];

        Assert.Equal(tokens, LexerRunner.Tokenize(source));
    }

    public static TheoryData<string> IdentifierCases()
    {
        return new TheoryData<string>
        {
            { "x" },
            { "Z" },
            { "_" },
            { "__init" },
            { "snake_case_1" },
            { "CamelCase09" },
            { "main" },
            { "read" },
            { "print" },
            { "Var" },
            { "WHILE" },
            { "True" },
            { "variable" },
            { "if_" },
            { "_if" },
            { "int32" },
        };
    }

    [Theory]
    [MemberData(nameof(IdentifierCases))]
    public void Can_read_identifiers(string source)
    {
        List<(TokenType Type, string Value)> tokens = [(TokenType.Identifier, source)];

        Assert.Equal(tokens, LexerRunner.Tokenize(source));
    }

    public static TheoryData<string> IntegerLiteralCases()
    {
        return new TheoryData<string>
        {
            { "0" },
            { "42" },
            { "007" },
            { "123456789012345678901234567890" },
        };
    }

    [Theory]
    [MemberData(nameof(IntegerLiteralCases))]
    public void Can_read_integer_literals(string source)
    {
        List<(TokenType Type, string Value)> tokens = [(TokenType.IntegerLiteral, source)];

        Assert.Equal(tokens, LexerRunner.Tokenize(source));
    }

    [Fact]
    public void Reads_minus_before_number_as_separate_operator()
    {
        List<(TokenType Type, string Value)> expected = [(TokenType.Minus, "-"), (TokenType.IntegerLiteral, "5")];

        Assert.Equal(expected, LexerRunner.Tokenize("-5"));
    }

    [Fact]
    public void Splits_number_followed_by_letters()
    {
        List<(TokenType Type, string Value)> expected = [(TokenType.IntegerLiteral, "12"), (TokenType.Identifier, "ab")];

        Assert.Equal(expected, LexerRunner.Tokenize("12ab"));
    }

    [Fact]
    public void Chooses_longest_operator()
    {
        List<(TokenType Type, string Value)> expected =
        [
            (TokenType.Equal, "=="),
            (TokenType.Assign, "="),
            (TokenType.LessOrEqual, "<="),
            (TokenType.Assign, "="),
            (TokenType.Less, "<"),
            (TokenType.Greater, ">"),
            (TokenType.NotEqual, "!="),
        ];

        Assert.Equal(expected, LexerRunner.Tokenize("===<==<>!="));
    }

    [Fact]
    public void Can_read_program()
    {
        const string source = "proc main() { var a: int[2]; a[0] = 1; print(a[0]); }";

        List<TokenType> expected =
        [
            TokenType.Proc, TokenType.Identifier, TokenType.LeftParenthesis, TokenType.RightParenthesis,
            TokenType.LeftBrace, TokenType.Var, TokenType.Identifier, TokenType.Colon, TokenType.IntType,
            TokenType.LeftBracket, TokenType.IntegerLiteral, TokenType.RightBracket, TokenType.Semicolon,
            TokenType.Identifier, TokenType.LeftBracket, TokenType.IntegerLiteral, TokenType.RightBracket,
            TokenType.Assign, TokenType.IntegerLiteral, TokenType.Semicolon, TokenType.Identifier,
            TokenType.LeftParenthesis, TokenType.Identifier, TokenType.LeftBracket, TokenType.IntegerLiteral,
            TokenType.RightBracket, TokenType.RightParenthesis, TokenType.Semicolon, TokenType.RightBrace,
        ];

        List<TokenType> actual = LexerRunner.Tokenize(source).Select(token => token.Type).ToList();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Stores_token_positions()
    {
        Lexer lexer = new("ab = 10");

        Assert.Equal(0, lexer.ReadToken().Position);
        Assert.Equal(3, lexer.ReadToken().Position);
        Assert.Equal(5, lexer.ReadToken().Position);
        Assert.Equal(7, lexer.ReadToken().Position);
    }

    [Fact]
    public void Repeats_end_of_file()
    {
        Lexer lexer = new("");

        Assert.Equal(TokenType.EndOfFile, lexer.ReadToken().Type);
        Assert.Equal(TokenType.EndOfFile, lexer.ReadToken().Type);
    }
}