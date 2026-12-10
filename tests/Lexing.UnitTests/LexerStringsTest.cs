using Lexing.UnitTests.Helpers;

using Xunit;

namespace Lexing.UnitTests;

public class LexerStringsTest
{
    public static TheoryData<string, string> StringLiteralCases()
    {
        return new TheoryData<string, string>
        {
            { "\"\"", "" },
            { "\"hello world\"", "hello world" },
            { "\"Привет, 世界 😀\"", "Привет, 世界 😀" },
            { "\"# not a comment\"", "# not a comment" },
            { "\"while 1 != 2\"", "while 1 != 2" },
            { "\"a\tb\"", "a\tb" },
            { "\"\\\"\"", "\"" },
            { "\"\\\\\"", "\\" },
            { "\"\\n\"", "\n" },
            { "\"\\r\"", "\r" },
            { "\"\\t\"", "\t" },
            { "\"\\\\n\"", "\\n" },
            { "\"say \\\"hi\\\"\\r\\n\"", "say \"hi\"\r\n" },
        };
    }

    [Theory]
    [MemberData(nameof(StringLiteralCases))]
    public void Can_read_string_literals(string source, string expected)
    {
        List<(TokenType Type, string Value)> tokens = [(TokenType.StringLiteral, expected)];

        Assert.Equal(tokens, LexerRunner.Tokenize(source));
    }

    [Fact]
    public void Closes_string_at_first_unescaped_quote()
    {
        List<(TokenType Type, string Value)> expected = [(TokenType.StringLiteral, "a"), (TokenType.Identifier, "b"), (TokenType.StringLiteral, "")];

        Assert.Equal(expected, LexerRunner.Tokenize("\"a\"b\"\""));
    }

    public static TheoryData<string> UnterminatedStringCases()
        {
            return new TheoryData<string>
            {
                { "\"" },
                { "\"abc" },
                { "\"abc\\\"" },
                { "\"abc\n\"" },
                { "\"abc\r\"" },
                { "\"abc\r\n\"" },
            };
        }

    [Theory]
    [MemberData(nameof(UnterminatedStringCases))]
    public void Rejects_unterminated_string(string source)
    {
        LexicalException error = Assert.Throws<LexicalException>(() => LexerRunner.Tokenize(source));

        Assert.StartsWith("Unterminated string literal", error.Message);
    }

    public static TheoryData<string> InvalidEscapeSequenceCases()
        {
            return new TheoryData<string>
            {
                { "\"\\a\"" },
                { "\"\\0\"" },
                { "\"\\N\"" },
                { "\"\\'\"" },
                { "\"\\\n\"" },
                { "\"\\" },
            };
        }

    [Theory]
    [MemberData(nameof(InvalidEscapeSequenceCases))]
    public void Rejects_invalid_escape_sequence(string source)
    {
        LexicalException error = Assert.Throws<LexicalException>(() => LexerRunner.Tokenize(source));

        Assert.StartsWith("Invalid escape sequence", error.Message);
        Assert.Equal(2, error.Column);
    }
}