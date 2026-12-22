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
        int position = _current.Position;
        List<Declaration> declarations = [];
        bool hasMain = false;

        do
        {
            ProcedureDeclaration procedure = ParseSubroutine();
            if (procedure.Name == "main")
            {
                if (hasMain)
                {
                    throw CreateError("Duplicate 'main'", procedure.Position);
                }

                if (procedure.ReturnsValue || procedure.Parameters.Count != 0)
                {
                    throw CreateError("Expected 'proc main()'", procedure.Position);
                }

                hasMain = true;
            }

            declarations.Add(procedure);
        }
        while (_current.Type is TokenType.Proc or TokenType.Func);

        if (_current.Type != TokenType.EndOfFile)
        {
            throw CreateError("Expected end of file");
        }

        if (!hasMain)
        {
            throw CreateError("Expected 'main'");
        }

        return new ProgramNode(position, declarations);
    }

    private ProcedureDeclaration ParseSubroutine()
    {
        int position = _current.Position;
        bool returnsValue = Match(TokenType.Func);
        if (!returnsValue)
        {
            Expect(TokenType.Proc, "proc");
        }

        (string name, List<Parameter> parameters) = ParseSignature();
        if (returnsValue)
        {
            ParseTypeAnnotation();
        }

        return new ProcedureDeclaration(position, name, parameters, returnsValue, ParseBlock());
    }

    private (string Name, List<Parameter> Parameters) ParseSignature()
    {
        Token name = ExpectName();
        Expect(TokenType.LeftParenthesis, "(");
        List<Parameter> parameters = [];
        if (_current.Type != TokenType.RightParenthesis)
        {
            do
            {
                parameters.Add(ParseParameter());
            }
            while (Match(TokenType.Comma));
        }

        Expect(TokenType.RightParenthesis, ")");
        return (name.Value, parameters);
    }

    private Parameter ParseParameter()
    {
        Token name = ExpectName();
        ParseTypeAnnotation();
        return new Parameter(name.Position, name.Value);
    }

    private void ParseTypeAnnotation()
    {
        Expect(TokenType.Colon, ":");
        Expect(TokenType.IntType, "int");
    }

    private BlockStatement ParseBlock()
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw CreateError("Block nesting is too deep");
        }

        int position = Expect(TokenType.LeftBrace, "{").Position;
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
        if (_current.Type == TokenType.LeftBrace)
        {
            return ParseBlock();
        }

        Statement statement = _current.Type switch
        {
            TokenType.Var or TokenType.Const => ParseVariableDeclaration(),
            TokenType.Return => ParseReturnStatement(),
            TokenType.Identifier when IsName("print") => ParsePrintStatement(),
            _ => ParseExpressionStatement(),
        };

        Expect(TokenType.Semicolon, ";");
        return statement;
    }

    private VariableDeclarationStatement ParseVariableDeclaration()
    {
        Token keyword = Advance();
        Token name = ExpectName();
        ParseTypeAnnotation();
        Expect(TokenType.Assign, "=");
        bool isConstant = keyword.Type == TokenType.Const;
        return new VariableDeclarationStatement(keyword.Position, name.Value, isConstant, ParseExpression());
    }

    private ReturnStatement ParseReturnStatement()
    {
        Token keyword = Advance();
        Expression? value = _current.Type == TokenType.Semicolon ? null : ParseExpression();
        return new ReturnStatement(keyword.Position, value);
    }

    private Statement ParseExpressionStatement()
    {
        int position = _current.Position;
        Expression expression = ParseExpression();
        if (!Match(TokenType.Assign))
        {
            return new ExpressionStatement(position, expression);
        }

        if (expression is not VariableExpression variable || variable.Position != position)
        {
            throw CreateError("Expected a variable name before '='", position);
        }

        return new AssignmentStatement(position, variable.Name, ParseExpression());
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
        else if (_current.Type == TokenType.Identifier && !IsName("print"))
        {
            Token name = Advance();
            if (!Match(TokenType.LeftParenthesis))
            {
                return new VariableExpression(name.Position, name.Value);
            }

            List<Expression> arguments = _current.Type == TokenType.RightParenthesis ? [] : ParseArguments();
            Expect(TokenType.RightParenthesis, ")");
            return new CallExpression(name.Position, name.Value, arguments);
        }
        else
        {
            throw CreateError("Expected an integer, a name or '('");
        }
    }

    private List<Expression> ParseArguments()
    {
        List<Expression> arguments = [];
        do
        {
            arguments.Add(ParseExpression());
        }
        while (Match(TokenType.Comma));

        return arguments;
    }

    private Token ExpectName()
    {
        if (_current.Type != TokenType.Identifier || IsName("print") || IsName("readInt"))
        {
            throw CreateError("Expected an identifier");
        }

        return Advance();
    }

    private bool Match(TokenType type)
    {
        if (_current.Type != type)
        {
            return false;
        }

        Advance();
        return true;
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