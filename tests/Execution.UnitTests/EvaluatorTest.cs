using System.Globalization;

using Ast;

using Xunit;

namespace Execution.UnitTests;

public class EvaluatorTest
{
    [Fact]
    public void Evaluates_long_left_associative_expression()
    {
        IntegerLiteralExpression one = new(0, 1);
        Expression sum = one;
        for (int i = 1; i < 100_000; ++i)
        {
            sum = new BinaryExpression(i, BinaryOperator.Add, sum, one);
        }

        ProgramNode program = CreateProgram(sum);
        using StringWriter output = new(CultureInfo.InvariantCulture);

        Evaluator.Execute(program, TextReader.Null, output);

        Assert.Equal("100000" + output.NewLine, output.ToString());
    }

    [Fact]
    public void Reads_operands_from_left_to_right()
    {
        ReadIntegerExpression left = new(1);
        ReadIntegerExpression right = new(13);
        ProgramNode program = CreateProgram(new BinaryExpression(11, BinaryOperator.Subtract, left, right));
        using StringReader input = new("10\n3\n");
        using StringWriter output = new(CultureInfo.InvariantCulture);

        Evaluator.Execute(program, input, output);

        Assert.Equal("7" + output.NewLine, output.ToString());
    }

    [Fact]
    public void Stops_before_reading_right_operand_when_left_operand_fails()
    {
        IntegerLiteralExpression one = new(0, 1);
        IntegerLiteralExpression zero = new(4, 0);
        BinaryExpression division = new(2, BinaryOperator.Divide, one, zero);
        ReadIntegerExpression read = new(10);
        ProgramNode program = CreateProgram(new BinaryExpression(8, BinaryOperator.Add, division, read));
        using StringReader input = new("42");

        RuntimeException error = Assert.Throws<RuntimeException>(
            () => Evaluator.Execute(program, input, TextWriter.Null));

        Assert.Equal(2, error.Position);
        Assert.IsType<DivideByZeroException>(error.InnerException);
        Assert.Equal("42", input.ReadLine());
    }

    [Fact]
    public void Program_keeps_its_own_copy_of_statements_and_declarations()
    {
        List<Statement> statements = [new PrintStatement(0, new IntegerLiteralExpression(6, 42))];
        BlockStatement body = new(0, statements);
        List<Declaration> declarations = [new ProcedureDeclaration(0, "main", body)];
        ProgramNode program = new(0, declarations);
        statements.Clear();
        declarations.Clear();
        using StringWriter output = new(CultureInfo.InvariantCulture);

        Evaluator.Execute(program, TextReader.Null, output);

        Assert.Equal("42" + output.NewLine, output.ToString());
    }

    [Fact]
    public void Keeps_parameters_and_arguments_after_source_lists_change()
    {
        List<Parameter> parameters = [new Parameter(7, "x")];
        List<Expression> arguments = [new IntegerLiteralExpression(40, 8)];
        ReturnStatement result = new(18, new VariableExpression(25, "x"));
        ProcedureDeclaration function = new(0, "f", parameters, true, new BlockStatement(16, [result]));
        PrintStatement print = new(32, new CallExpression(38, "f", arguments));
        ProcedureDeclaration main = new(27, "main", new BlockStatement(30, [print]));
        ProgramNode program = new(0, [function, main]);
        parameters.Clear();
        arguments.Clear();
        using StringWriter output = new(CultureInfo.InvariantCulture);

        Evaluator.Execute(program, TextReader.Null, output);

        Assert.Equal("8" + output.NewLine, output.ToString());
    }

    [Fact]
    public void Checks_constant_assignment_before_reading_input()
    {
        VariableDeclarationStatement constant = new(7, "n", true, new ReadIntegerExpression(24));
        AssignmentStatement assignment = new(35, "n", new IntegerLiteralExpression(39, 2));
        BlockStatement body = new(5, [constant, assignment]);
        ProgramNode program = new(0, [new ProcedureDeclaration(0, "main", body)]);
        using StringReader input = new("13");

        SemanticException error = Assert.Throws<SemanticException>(
            () => Evaluator.Execute(program, input, TextWriter.Null));

        Assert.Equal(35, error.Position);
        Assert.Equal("13", input.ReadLine());
    }

    private static ProgramNode CreateProgram(Expression expression)
    {
        BlockStatement body = new(0, [new PrintStatement(0, expression)]);
        return new ProgramNode(0, [new ProcedureDeclaration(0, "main", body)]);
    }
}