using Ast;

using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserExpressionsTest
{
    public static TheoryData<string, string> ExpressionCases()
    {
        return new TheoryData<string, string>
        {
            { "1 + 2 * 3", "(Add 1 (Multiply 2 3))" },
            { "(1 + 2) * 3", "(Multiply (Add 1 2) 3)" },
            { "9 - 3 - 1", "(Subtract (Subtract 9 3) 1)" },
            { "9 / 3 % 2", "(Remainder (Divide 9 3) 2)" },
            { "2 ^ 3 ^ 4", "(Power 2 (Power 3 4))" },
            { "-2 ^ 2", "(Negate (Power 2 2))" },
            { "(-2) ^ 2", "(Power (Negate 2) 2)" },
            { "--+7", "(Negate (Negate (Plus 7)))" },
            { "readInt() - 3", "(Subtract readInt 3)" },
            { "1 / 0", "(Divide 1 0)" },
            { "2 ^ -1", "(Power 2 (Negate 1))" },
        };
    }

    [Theory]
    [MemberData(nameof(ExpressionCases))]
    public void Preserves_expression_structure(string expression, string expected)
    {
        ProgramNode program = ParserRunner.Parse($"proc main() {{ {expression}; }}");

        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(
            Assert.Single(program.Declarations));

        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(
            Assert.Single(procedure.Body.Statements));

        Assert.Equal(expected, Describe(statement.Expression));
    }

    public static TheoryData<string, int> IntegerCases()
    {
        return new TheoryData<string, int>
        {
            { "0007", 7 },
            { "2147483647", int.MaxValue },
            { "-2147483648", int.MinValue },
            { "-0002147483648", int.MinValue },
        };
    }

    [Theory]
    [MemberData(nameof(IntegerCases))]
    public void Stores_integer_value(string expression, int expected)
    {
        ProgramNode program = ParserRunner.Parse($"proc main() {{ {expression}; }}");

        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(
            Assert.Single(program.Declarations));

        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(
            Assert.Single(procedure.Body.Statements));

        IntegerLiteralExpression literal = Assert.IsType<IntegerLiteralExpression>(
            statement.Expression);

        Assert.Equal(14, literal.Position);
        Assert.Equal(expected, literal.Value);
    }

    private static string Describe(Expression expression)
    {
        return expression switch
        {
            IntegerLiteralExpression literal => literal.Value.ToString(),
            ReadIntegerExpression => "readInt",
            UnaryExpression unary =>
                $"({unary.Operator} {Describe(unary.Operand)})",
            BinaryExpression binary =>
                $"({binary.Operator} {Describe(binary.Left)} {Describe(binary.Right)})",
            _ => throw new InvalidOperationException("Unknown expression type"),
        };
    }
}