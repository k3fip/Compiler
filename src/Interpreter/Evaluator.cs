using System.Globalization;

using Parsing;

namespace Interpreter;

/// <summary>
///  Выполняет команды программы, сохраняя промежуточные значения в стеке.
/// </summary>
internal static class Evaluator
{
    public static void Execute(IReadOnlyList<Instruction> instructions, TextReader input, TextWriter output)
    {
        Stack<int> values = new();
        foreach (Instruction instruction in instructions)
        {
            try
            {
                switch (instruction.Operation)
                {
                    case Operation.Push:
                        values.Push(instruction.Value);
                        break;
                    case Operation.Read:
                        values.Push(ReadInteger(input));
                        break;
                    case Operation.Print:
                        output.WriteLine(values.Pop().ToString(CultureInfo.InvariantCulture));
                        break;
                    case Operation.Discard:
                        values.Pop();
                        break;
                    case Operation.Negate:
                        values.Push(checked(-values.Pop()));
                        break;
                    default:
                        int right = values.Pop();
                        int left = values.Pop();
                        values.Push(EvaluateBinary(instruction.Operation, left, right));
                        break;
                }
            }
            catch (Exception ex) when (ex is ArithmeticException or FormatException)
            {
                string reason = ex switch
                {
                    OverflowException => "Integer overflow",
                    DivideByZeroException => "Division by zero",
                    _ => ex.Message,
                };
                throw new RuntimeException(reason, instruction.Position, ex);
            }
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

    private static int EvaluateBinary(Operation operation, int left, int right)
    {
        checked
        {
            return operation switch
            {
                Operation.Add => left + right,
                Operation.Subtract => left - right,
                Operation.Multiply => left * right,
                Operation.Divide => left / right,

                // Для int.MinValue и -1 остаток равен нулю, хотя частное не помещается в int.
                Operation.Remainder => (int)((long)left % right),
                Operation.Power => Power(left, right),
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
}