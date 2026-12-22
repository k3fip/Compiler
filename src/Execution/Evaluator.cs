using System.Globalization;

using Ast;

namespace Execution;

/// <summary>
///  Обходит AST и вычисляет выражения с помощью стека значений.
/// </summary>
public sealed class Evaluator : IAstVisitor
{
    private readonly Stack<int> _values = new();
    private readonly Stack<Action> _pending = new();
    private readonly TextReader _input;
    private readonly TextWriter _output;

    private Evaluator(TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        _input = input;
        _output = output;
    }

    public static void Execute(ProgramNode program, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(program);

        Evaluator evaluator = new(input, output);
        program.Accept(evaluator);
    }

    public void Visit(ProgramNode node)
    {
        foreach (Declaration declaration in node.Declarations)
        {
            declaration.Accept(this);
        }
    }

    public void Visit(ProcedureDeclaration node)
    {
        node.Body.Accept(this);
    }

    public void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public void Visit(ExpressionStatement node)
    {
        EvaluateExpression(node.Expression);
    }

    public void Visit(PrintStatement node)
    {
        int value = EvaluateExpression(node.Expression);
        _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    public void Visit(IntegerLiteralExpression node)
    {
        _values.Push(node.Value);
    }

    public void Visit(ReadIntegerExpression node)
    {
        try
        {
            _values.Push(ReadInteger(_input));
        }
        catch (FormatException ex)
        {
            throw CreateRuntimeException(ex, node.Position);
        }
    }

    public void Visit(UnaryExpression node)
    {
        _pending.Push(() => ApplyUnary(node));
        _pending.Push(() => node.Operand.Accept(this));
    }

    public void Visit(BinaryExpression node)
    {
        // Стек снимает действия в обратном порядке. Сначала вычисляется левый операнд.
        _pending.Push(() => ApplyBinary(node));
        _pending.Push(() => node.Right.Accept(this));
        _pending.Push(() => node.Left.Accept(this));
    }

    private int EvaluateExpression(Expression expression)
    {
        expression.Accept(this);
        while (_pending.TryPop(out Action? action))
        {
            action();
        }

        return _values.Pop();
    }

    private void ApplyUnary(UnaryExpression node)
    {
        int operand = _values.Pop();
        try
        {
            int result = node.Operator switch
            {
                UnaryOperator.Plus => operand,
                UnaryOperator.Negate => checked(-operand),
                _ => throw new InvalidOperationException("Unknown unary operation"),
            };

            _values.Push(result);
        }
        catch (OverflowException ex)
        {
            throw CreateRuntimeException(ex, node.Position);
        }
    }

    private void ApplyBinary(BinaryExpression node)
    {
        int right = _values.Pop();
        int left = _values.Pop();
        try
        {
            _values.Push(EvaluateBinary(node.Operator, left, right));
        }
        catch (ArithmeticException ex)
        {
            throw CreateRuntimeException(ex, node.Position);
        }
    }

    private static int ReadInteger(TextReader input)
    {
        string line = input.ReadLine() ?? throw new FormatException("Unexpected end of input");
        string number = line.Trim(' ', '\t');
        if (number.Contains('\0')
            || !int.TryParse(number, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
        {
            throw new FormatException("Expected a signed 32-bit integer");
        }

        return value;
    }

    private static int EvaluateBinary(BinaryOperator operation, int left, int right)
    {
        checked
        {
            return operation switch
            {
                BinaryOperator.Add => left + right,
                BinaryOperator.Subtract => left - right,
                BinaryOperator.Multiply => left * right,
                BinaryOperator.Divide => left / right,

                // Для int.MinValue и -1 остаток равен нулю, хотя частное не помещается в int.
                BinaryOperator.Remainder => (int)((long)left % right),
                BinaryOperator.Power => Power(left, right),
                _ => throw new InvalidOperationException("Unknown binary operation"),
            };
        }
    }

    private static int Power(int number, int exponent)
    {
        if (exponent < 0)
        {
            throw new ArithmeticException("Negative exponent");
        }

        int result = 1;
        while (exponent > 0)
        {
            if ((exponent & 1) != 0)
            {
                result = checked(result * number);
            }

            exponent >>= 1;
            if (exponent > 0)
            {
                number = checked(number * number);
            }
        }

        return result;
    }

    private static RuntimeException CreateRuntimeException(Exception ex, int position)
    {
        string reason = ex switch
        {
            OverflowException => "Integer overflow",
            DivideByZeroException => "Division by zero",
            _ => ex.Message,
        };

        return new RuntimeException(reason, position, ex);
    }
}