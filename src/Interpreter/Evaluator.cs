using System.Globalization;

using Ast;
using Parsing;

namespace Interpreter;

/// <summary>
///  Выполняет команды программы, сохраняя промежуточные значения в стеке.
/// </summary>
internal sealed class Evaluator : IAstVisitor
{
    private readonly Stack<int> _values = new();
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public Evaluator(TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        _input = input;
        _output = output;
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
        node.Operand.Accept(this);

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

    public void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);

        int right = _values.Pop();
        int left = _values.Pop();

        try
        {
            int result = EvaluateBinary(node.Operator, left, right);
            _values.Push(result);
        }
        catch (ArithmeticException ex)
        {
            throw CreateRuntimeException(ex, node.Position);
        }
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
        node.Expression.Accept(this);
        _values.Pop();
    }

    public void Visit(PrintStatement node)
    {
        node.Expression.Accept(this);

        int value = _values.Pop();
        _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    public static void Execute(ProgramNode program, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(program);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        Evaluator evaluator = new(input, output);
        program.Accept(evaluator);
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