using System.Text;

using Lexing.UnitTests.Helpers;

using Xunit;

namespace Lexing.UnitTests;

public class LexerErrorsTest
{
    public static TheoryData<string, string> UnknownCharacterCases()
    {
        return new TheoryData<string, string>
        {
            { "!", "U+0021" },
            { "@", "U+0040" },
            { "'", "U+0027" },
            { "я", "U+044F" },
            { "😀", "U+1F600" },
            { "\f", "U+000C" },
            { "\u00A0", "U+00A0" },
            { "\uFEFF", "U+FEFF" },
        };
    }

    [Theory]
    [MemberData(nameof(UnknownCharacterCases))]
    public void Rejects_unknown_character(string source, string codePoint)
    {
        LexicalException error = Assert.Throws<LexicalException>(() => LexerRunner.Tokenize(source));

        Assert.Equal($"Unexpected character {codePoint} at line 1, column 1", error.Message);
    }

    public static TheoryData<string> ErrorLocationCases()
    {
        return new TheoryData<string>
        {
            { "a\n  @" },
            { "a\r  @" },
            { "a\r\n  @" },
        };
    }

    [Theory]
    [MemberData(nameof(ErrorLocationCases))]
    public void Reports_error_location(string source)
    {
        LexicalException error = Assert.Throws<LexicalException>(() => LexerRunner.Tokenize(source));

        Assert.Equal((2, 3), (error.Line, error.Column));
    }

    [Fact]
    public void Can_read_tokens_from_file()
    {
        using TempFile file = TempFile.Create(Encoding.UTF8.GetBytes("\"Привет\""));

        Token token = Lexer.FromFile(file.Path).ReadToken();

        Assert.Equal(new Token(TokenType.StringLiteral, "Привет", 0), token);
    }

    [Fact]
    public void Supports_standard_exception_constructors()
    {
        InvalidOperationException inner = new();

        Assert.NotEmpty(new LexicalException().Message);
        Assert.Equal("reason", new LexicalException("reason").Message);
        Assert.Same(inner, new LexicalException("reason", inner).InnerException);
    }

    [Fact]
    public void Rejects_file_with_byte_order_mark()
    {
        using TempFile file = TempFile.Create([0xEF, 0xBB, 0xBF, 0x61]);
        Lexer lexer = Lexer.FromFile(file.Path);

        Assert.Throws<LexicalException>(() => lexer.ReadToken());
    }

    [Fact]
    public void Rejects_file_with_invalid_utf8()
    {
        using TempFile file = TempFile.Create([0xC3, 0x28]);

        Assert.Throws<DecoderFallbackException>(() => Lexer.FromFile(file.Path));
    }
}