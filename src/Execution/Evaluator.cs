using System.Globalization;
using System.Runtime.CompilerServices;

using Ast;

namespace Execution;

/// <summary>
///  Обходит AST и вычисляет выражения с помощью стека значений.
/// </summary>
public sealed class Evaluator : IAstVisitor
{
    private readonly Stack<int> _values = new();
    private readonly Stack<Action> _pending = new();
    private readonly Stack<Dictionary<string, int>> _scopes = new();
    private readonly IReadOnlyDictionary<string, ProcedureDeclaration> _procedures;
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private bool _returned;
    private int? _returnValue;

    private Evaluator(
        IReadOnlyDictionary<string, ProcedureDeclaration> procedures,
        TextReader input,
        TextWriter output)
    {
        _procedures = procedures;
        _input = input;
        _output = output;
        _scopes.Push(new Dictionary<string, int>(StringComparer.Ordinal));
    }

    public static void Execute(ProgramNode program, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(program);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        ProgramValidator validator = new();
        Evaluator evaluator = new(validator.Validate(program), input, output);
        program.Accept(evaluator);
    }

    public void Visit(ProgramNode node)
    {
        _procedures["main"].Accept(this);
    }

    public void Visit(ProcedureDeclaration node)
    {
        ExecuteBlock(node.Body);
    }

    public void Visit(BlockStatement node)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new RuntimeException("Block nesting is too deep", node.Position);
        }

        _scopes.Push(new Dictionary<string, int>(StringComparer.Ordinal));
        ExecuteBlock(node);
        _scopes.Pop();
    }

    public void Visit(VariableDeclarationStatement node)
    {
        int value = EvaluateExpression(node.Initializer);
        _scopes.Peek().Add(node.Name, value);
    }

    public void Visit(AssignmentStatement node)
    {
        int value = EvaluateExpression(node.Value);
        FindScope(node.Name)[node.Name] = value;
    }

    public void Visit(ReturnStatement node)
    {
        _returnValue = node.Value is null ? null : EvaluateExpression(node.Value);
        _returned = true;
    }

    public void Visit(ExpressionStatement node)
    {
        ExecuteExpression(node.Expression);
        _values.Clear();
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

    public void Visit(VariableExpression node)
    {
        _values.Push(FindScope(node.Name)[node.Name]);
    }

    public void Visit(CallExpression node)
    {
        _pending.Push(() => ApplyCall(node));
        for (int i = node.Arguments.Count - 1; i >= 0; --i)
        {
            Expression argument = node.Arguments[i];
            _pending.Push(() => argument.Accept(this));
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

    private void ExecuteBlock(BlockStatement block)
    {
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);
            if (_returned)
            {
                break;
            }
        }
    }

    private Dictionary<string, int> FindScope(string name)
    {
        return _scopes.First(scope => scope.ContainsKey(name));
    }

    private int EvaluateExpression(Expression expression)
    {
        ExecuteExpression(expression);
        return _values.Pop();
    }

    private void ExecuteExpression(Expression expression)
    {
        expression.Accept(this);
        while (_pending.TryPop(out Action? action))
        {
            action();
        }
    }

    private void ApplyCall(CallExpression node)
    {
        int[] arguments = new int[node.Arguments.Count];
        for (int i = arguments.Length - 1; i >= 0; --i)
        {
            arguments[i] = _values.Pop();
        }

        BuiltInFunction? builtIn = BuiltInFunction.Find(node.Name);
        if (builtIn is not null)
        {
            try
            {
                _values.Push(builtIn.Invoke(arguments));
            }
            catch (OverflowException ex)
            {
                throw CreateRuntimeException(ex, node.Position);
            }

            return;
        }

        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new RuntimeException("Call depth exceeded", node.Position);
        }

        // Вызов получает собственные локальные имена и стеки вычислений.
        ProcedureDeclaration procedure = _procedures[node.Name];
        Evaluator callee = new(_procedures, _input, _output);
        for (int i = 0; i < arguments.Length; ++i)
        {
            callee._scopes.Peek().Add(procedure.Parameters[i].Name, arguments[i]);
        }

        procedure.Accept(callee);
        if (callee._returnValue is int value)
        {
            _values.Push(value);
        }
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