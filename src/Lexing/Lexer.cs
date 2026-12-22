using System.Text;

namespace Lexing;

/// <summary>
///  Лексический анализатор языка Step.
/// </summary>
public sealed class Lexer
{
    private static readonly Dictionary<string, TokenType> Keywords = new(StringComparer.Ordinal)
    {
        ["var"] = TokenType.Var,
        ["const"] = TokenType.Const,
        ["record"] = TokenType.Record,
        ["int"] = TokenType.IntType,
        ["string"] = TokenType.StringType,
        ["boolean"] = TokenType.BooleanType,
        ["func"] = TokenType.Func,
        ["proc"] = TokenType.Proc,
        ["return"] = TokenType.Return,
        ["if"] = TokenType.If,
        ["else"] = TokenType.Else,
        ["while"] = TokenType.While,
        ["true"] = TokenType.True,
        ["false"] = TokenType.False,
        ["not"] = TokenType.Not,
        ["and"] = TokenType.And,
        ["or"] = TokenType.Or,
    };

    private readonly TextScanner _scanner;

    public Lexer(string source)
    {
        _scanner = new TextScanner(source);
    }

    /// <summary>
    ///  Загружает файл в память. Файл должен быть в UTF-8: BOM не пропускается и приводит к лексической ошибке.
    /// </summary>
    public static Lexer FromFile(string path)
    {
        UTF8Encoding encoding = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        return new Lexer(encoding.GetString(File.ReadAllBytes(path)));
    }

    /// <summary>
    ///  Читает следующую лексему. После конца текста всегда возвращает EndOfFile.
    /// </summary>
    public Token ReadToken()
    {
        SkipWhitespacesAndComments();

        char? current = _scanner.Peek();
        if (current is null)
        {
            return new Token(TokenType.EndOfFile, "", _scanner.Position);
        }

        if (IsIdentifierStart(current))
        {
            return ReadIdentifierOrKeyword();
        }

        if (IsDigit(current))
        {
            return ReadIntegerLiteral();
        }

        if (current == '"')
        {
            return ReadStringLiteral();
        }

        return ReadOperatorOrDelimiter();
    }

    /// <summary>
    ///  Возвращает строку и столбец для диагностики ошибок в исходном тексте.
    /// </summary>
    public (int Line, int Column) GetLocation(int position)
    {
        return _scanner.GetLocation(position);
    }

    private static bool IsIdentifierStart(char? c)
    {
        return c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_';
    }

    private static bool IsDigit(char? c)
    {
        return c is >= '0' and <= '9';
    }

    private void SkipWhitespacesAndComments()
    {
        while (true)
        {
            switch (_scanner.Peek())
            {
                case ' ' or '\t' or '\r' or '\n':
                    _scanner.Advance();
                    break;
                case '#':
                    SkipComment();
                    break;
                default:
                    return;
            }
        }
    }

    private void SkipComment()
    {
        while (_scanner.Peek() is not null and not '\r' and not '\n')
        {
            _scanner.Advance();
        }
    }

    private Token ReadIdentifierOrKeyword()
    {
        int start = _scanner.Position;
        while (IsIdentifierStart(_scanner.Peek()) || IsDigit(_scanner.Peek()))
        {
            _scanner.Advance();
        }

        string word = _scanner.GetTextFrom(start);
        TokenType type = Keywords.GetValueOrDefault(word, TokenType.Identifier);
        return new Token(type, word, start);
    }

    private Token ReadIntegerLiteral()
    {
        int start = _scanner.Position;
        while (IsDigit(_scanner.Peek()))
        {
            _scanner.Advance();
        }

        return new Token(TokenType.IntegerLiteral, _scanner.GetTextFrom(start), start);
    }

    private Token ReadStringLiteral()
    {
        int start = _scanner.Position;
        _scanner.Advance();

        StringBuilder value = new();
        while (true)
        {
            switch (_scanner.Peek())
            {
                case null or '\r' or '\n':
                    throw CreateError("Unterminated string literal", start);
                case '"':
                    _scanner.Advance();
                    return new Token(TokenType.StringLiteral, value.ToString(), start);
                case '\\':
                    value.Append(ReadEscapeSequence());
                    break;
                case char c:
                    value.Append(c);
                    _scanner.Advance();
                    break;
            }
        }
    }

    private char ReadEscapeSequence()
    {
        char result = _scanner.Peek(1) switch
        {
            '"' => '"',
            '\\' => '\\',
            'n' => '\n',
            'r' => '\r',
            't' => '\t',
            _ => throw CreateError("Invalid escape sequence", _scanner.Position),
        };
        _scanner.Advance(2);

        return result;
    }

    private Token ReadOperatorOrDelimiter()
    {
        int start = _scanner.Position;
        (TokenType type, int length) = (_scanner.Peek(), _scanner.Peek(1)) switch
        {
            ('=', '=') => (TokenType.Equal, 2),
            ('!', '=') => (TokenType.NotEqual, 2),
            ('<', '=') => (TokenType.LessOrEqual, 2),
            ('>', '=') => (TokenType.GreaterOrEqual, 2),
            ('=', _) => (TokenType.Assign, 1),
            ('<', _) => (TokenType.Less, 1),
            ('>', _) => (TokenType.Greater, 1),
            ('+', _) => (TokenType.Plus, 1),
            ('-', _) => (TokenType.Minus, 1),
            ('*', _) => (TokenType.Star, 1),
            ('/', _) => (TokenType.Slash, 1),
            ('%', _) => (TokenType.Percent, 1),
            ('^', _) => (TokenType.Power, 1),
            ('(', _) => (TokenType.LeftParenthesis, 1),
            (')', _) => (TokenType.RightParenthesis, 1),
            ('{', _) => (TokenType.LeftBrace, 1),
            ('}', _) => (TokenType.RightBrace, 1),
            ('[', _) => (TokenType.LeftBracket, 1),
            (']', _) => (TokenType.RightBracket, 1),
            ('.', _) => (TokenType.Dot, 1),
            (':', _) => (TokenType.Colon, 1),
            (',', _) => (TokenType.Comma, 1),
            (';', _) => (TokenType.Semicolon, 1),
            _ => throw CreateError($"Unexpected character U+{_scanner.GetCodePoint(start):X4}", start),
        };
        _scanner.Advance(length);

        return new Token(type, _scanner.GetTextFrom(start), start);
    }

    private LexicalException CreateError(string reason, int position)
    {
        (int line, int column) = _scanner.GetLocation(position);
        return new LexicalException(reason, line, column);
    }
}