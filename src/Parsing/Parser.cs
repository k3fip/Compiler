using System.Globalization;
using System.Runtime.CompilerServices;

using Ast;

using Lexing;

namespace Parsing;

/// <summary>
///  Разбирает программу целиком. Строит абстрактное синтаксическое дерево.
/// </summary>
public sealed class Parser
{
    private readonly Lexer _lexer;
    private Token _current;

    public Parser(Lexer lexer)
    {
        _lexer = lexer;
        _current = lexer.ReadToken();
    }

    public ProgramNode ParseProgram()
    {
        Token proc = Expect(TokenType.Proc, "proc");

        if (!IsName("main"))
        {
            throw CreateError("Expected 'main'");
        }

        Token main = Advance();

        Expect(TokenType.LeftParenthesis, "(");
        Expect(TokenType.RightParenthesis, ")");

        BlockStatement body = ParseBlock();

        if (_current.Type != TokenType.EndOfFile)
        {
            throw CreateError("Expected end of file");
        }

        ProcedureDeclaration procedure = new(proc.Position, main.Value, body);
        List<Declaration> declarations = [procedure];

        return new ProgramNode(proc.Position, declarations);
    }

    private BlockStatement ParseBlock()
    {
        int position = _current.Position;
        Expect(TokenType.LeftBrace, "{");
        List<Statement> statements = [];

        while (_current.Type is not (TokenType.RightBrace or TokenType.EndOfFile))
        {
            statements.Add(ParseStatement());
        }

        Expect(TokenType.RightBrace, "}");

        return new BlockStatement(position, statements);
    }

    private Statement ParseStatement()
    {
        Statement statement;

        if (IsName("print"))
        {
            statement = ParsePrintStatement();
        }
        else
        {
            int position = _current.Position;
            Expression expression = ParseExpression();
            statement = new ExpressionStatement(position, expression);
        }

        Expect(TokenType.Semicolon, ";");

        return statement;
    }

    private PrintStatement ParsePrintStatement()
    {
        Token print = Advance();
        Expect(TokenType.LeftParenthesis, "(");
        Expression expression = ParseExpression();
        Expect(TokenType.RightParenthesis, ")");

        return new PrintStatement(print.Position, expression);
    }

    private Expression ParseExpression()
    {
        Expression left = ParseMultiplicativeExpression();

        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            Token operatorToken = Advance();
            Expression right = ParseMultiplicativeExpression();

            BinaryOperator operation = operatorToken.Type == TokenType.Plus
                ? BinaryOperator.Add
                : BinaryOperator.Subtract;

            left = new BinaryExpression(operatorToken.Position, operation, left, right);
        }

        return left;
    }

    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();

        while (_current.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            Token operatorToken = Advance();
            Expression right = ParseUnaryExpression();

            BinaryOperator operation = operatorToken.Type switch
            {
                TokenType.Star => BinaryOperator.Multiply,
                TokenType.Slash => BinaryOperator.Divide,
                _ => BinaryOperator.Remainder,
            };

            left = new BinaryExpression(operatorToken.Position, operation, left, right);
        }

        return left;
    }

    private Expression ParseUnaryExpression()
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw CreateError("Expression nesting is too deep");
        }

        if (_current.Type is not (TokenType.Minus or TokenType.Plus))
        {
            return ParsePowerExpression();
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

            return new IntegerLiteralExpression(sign.Position, int.MinValue);
        }

        Expression operand = ParseUnaryExpression();

        UnaryOperator operation = sign.Type == TokenType.Minus
            ? UnaryOperator.Negate
            : UnaryOperator.Plus;

        return new UnaryExpression(sign.Position, operation, operand);
    }

    private Expression ParsePowerExpression()
    {
        Expression left = ParsePrimaryExpression();
        if (_current.Type == TokenType.Power)
        {
            Token power = Advance();
            Expression right = ParseUnaryExpression();
            return new BinaryExpression(power.Position, BinaryOperator.Power, left, right);
        }

        return left;
    }

    private Expression ParsePrimaryExpression()
    {
        if (_current.Type == TokenType.IntegerLiteral)
        {
            if (!int.TryParse(_current.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int value))
            {
                throw CreateError("Integer literal out of range");
            }

            Token literal = Advance();
            return new IntegerLiteralExpression(literal.Position, value);
        }
        else if (_current.Type == TokenType.LeftParenthesis)
        {
            Advance();
            Expression expression = ParseExpression();
            Expect(TokenType.RightParenthesis, ")");
            return expression;
        }
        else if (IsName("readInt"))
        {
            Token read = Advance();
            Expect(TokenType.LeftParenthesis, "(");
            Expect(TokenType.RightParenthesis, ")");
            return new ReadIntegerExpression(read.Position);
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

    private Token Expect(TokenType type, string spelling)
    {
        if (_current.Type != type)
        {
            throw CreateError($"Expected '{spelling}'");
        }

        return Advance();
    }

    private SyntaxException CreateError(string reason, int? position = null)
    {
        (int line, int column) = _lexer.GetLocation(position ?? _current.Position);
        return new SyntaxException(reason, line, column);
    }
}