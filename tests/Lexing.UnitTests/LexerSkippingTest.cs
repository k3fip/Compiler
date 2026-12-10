using Lexing.UnitTests.Helpers;

using Xunit;

namespace Lexing.UnitTests;

public class LexerSkippingTest
{
    public static TheoryData<string> WhitespaceAndCommentCases()
    {
        return new TheoryData<string>
        {
            { "a b" },
            { "a\tb" },
            { "a\nb" },
            { "a\rb" },
            { "a\r\nb" },
            { " \t\r\n a \t\r\n b \t\r\n " },
            { "a# comment\nb" },
            { "a # comment\rb" },
            { "a # comment\r\nb" },
            { "# first\n# second\na\nb # last" },
            { "a b # \"unclosed @ \\q" },
            { "a b #" },
        };
    }

    [Theory]
    [MemberData(nameof(WhitespaceAndCommentCases))]
    public void Skips_whitespaces_and_comments(string source)
    {
        List<(TokenType Type, string Value)> expected = [(TokenType.Identifier, "a"), (TokenType.Identifier, "b")];

        Assert.Equal(expected, LexerRunner.Tokenize(source));
    }

    public static TheoryData<string> EmptyProgramCases()
    {
        return new TheoryData<string>
        {
            { "" },
            { "   \t\r\n" },
            { "# only comment" },
        };
    }

    [Theory]
    [MemberData(nameof(EmptyProgramCases))]
    public void Returns_no_tokens_for_empty_program(string source)
    {
        Assert.Empty(LexerRunner.Tokenize(source));
    }
}