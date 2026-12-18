using System.Globalization;
using System.Runtime.CompilerServices;

using Lexing;

namespace Parsing;

/// <summary>
///  Разбирает программу целиком. Каждую операцию записывает после её операндов.
/// </summary>
public sealed class Parser
{
    private readonly Lexer _lexer;
    private readonly List<Instruction> _instructions = [];
    private Token _current;

    public Parser(Lexer lexer)
    {
        _lexer = lexer;
        _current = lexer.ReadToken();
    }

    public IReadOnlyList<Instruction> ParseProgram()
    {
        Expect(TokenType.Proc, "proc");
        if (!IsName("main"))
        {
            throw CreateError("Expected 'main'");
        }

        Advance();
        Expect(TokenType.LeftParenthesis, "(");
        Expect(TokenType.RightParenthesis, ")");
        ParseBlock();
        if (_current.Type != TokenType.EndOfFile)
        {
            throw CreateError("Expected end of file");
        }

        return _instructions;
    }

    private void ParseBlock()
    {
        Expect(TokenType.LeftBrace, "{");
        while (_current.Type is not (TokenType.RightBrace or TokenType.EndOfFile))
        {
            ParseStatement();
        }

        Expect(TokenType.RightBrace, "}");
    }

    private void ParseStatement()
    {
        if (IsName("print"))
        {
            ParsePrintStatement();
        }
        else
        {
            ParseExpression();
            _instructions.Add(new Instruction(Operation.Discard, _current.Position));
        }

        Expect(TokenType.Semicolon, ";");
    }

    private void ParsePrintStatement()
    {
        Token print = Advance();
        Expect(TokenType.LeftParenthesis, "(");
        ParseExpression();
        Expect(TokenType.RightParenthesis, ")");
        _instructions.Add(new Instruction(Operation.Print, print.Position));
    }

    private void ParseExpression()
    {
        ParseMultiplicativeExpression();
        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            Token operatorToken = Advance();
            ParseMultiplicativeExpression();
            Operation operation = operatorToken.Type == TokenType.Plus ? Operation.Add : Operation.Subtract;
            _instructions.Add(new Instruction(operation, operatorToken.Position));
        }
    }

    private void ParseMultiplicativeExpression()
    {
        ParseUnaryExpression();
        while (_current.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            Token operatorToken = Advance();
            ParseUnaryExpression();
            Operation operation = operatorToken.Type switch
            {
                TokenType.Star => Operation.Multiply,
                TokenType.Slash => Operation.Divide,
                _ => Operation.Remainder,
            };
            _instructions.Add(new Instruction(operation, operatorToken.Position));
        }
    }

    private void ParseUnaryExpression()
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw CreateError("Expression nesting is too deep");
        }

        if (_current.Type is not (TokenType.Minus or TokenType.Plus))
        {
            ParsePowerExpression();
            return;
        }

        Token sign = Advance();
        if (sign.Type == TokenType.Minus && _current.Type == TokenType.IntegerLiteral
            && _current.Value.TrimStart('0') == "2147483648")
        {
            // Модуль int.MinValue допустим только непосредственно под унарным минусом.
            Token literal = Advance();
            if (_current.Type == TokenType.Power)
            {
                throw CreateError("Integer literal out of range", literal.Position);
            }

            _instructions.Add(new Instruction(Operation.Push, sign.Position, int.MinValue));
            return;
        }

        ParseUnaryExpression();
        if (sign.Type == TokenType.Minus)
        {
            _instructions.Add(new Instruction(Operation.Negate, sign.Position));
        }
    }

    private void ParsePowerExpression()
    {
        ParsePrimaryExpression();
        if (_current.Type == TokenType.Power)
        {
            Token power = Advance();
            ParseUnaryExpression();
            _instructions.Add(new Instruction(Operation.Power, power.Position));
        }
    }

    private void ParsePrimaryExpression()
    {
        if (_current.Type == TokenType.IntegerLiteral)
        {
            if (!int.TryParse(_current.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int value))
            {
                throw CreateError("Integer literal out of range");
            }

            Token literal = Advance();
            _instructions.Add(new Instruction(Operation.Push, literal.Position, value));
        }
        else if (_current.Type == TokenType.LeftParenthesis)
        {
            Advance();
            ParseExpression();
            Expect(TokenType.RightParenthesis, ")");
        }
        else if (IsName("readInt"))
        {
            Token read = Advance();
            Expect(TokenType.LeftParenthesis, "(");
            Expect(TokenType.RightParenthesis, ")");
            _instructions.Add(new Instruction(Operation.Read, read.Position));
        }
        else
        {
            throw CreateError("Expected an integer, 'readInt()' or '('");
        }
    }

    private bool IsName(string name)
    {
        return _current.Type == TokenType.Identifier && _current.Value == name;
    }

    private Token Advance()
    {
        Token previous = _current;
        _current = _lexer.ReadToken();
        return previous;
    }

    private void Expect(TokenType type, string spelling)
    {
        if (_current.Type != type)
        {
            throw CreateError($"Expected '{spelling}'");
        }

        Advance();
    }

    private SyntaxException CreateError(string reason, int? position = null)
    {
        (int line, int column) = _lexer.GetLocation(position ?? _current.Position);
        return new SyntaxException(reason, line, column);
    }
}