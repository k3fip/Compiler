using Ast;

using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserStatementsTest
{
    [Fact]
    public void Allows_empty_main()
    {
        ProgramNode program = ParserRunner.Parse("proc main() {}");

        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(
            Assert.Single(program.Declarations));

        Assert.Empty(procedure.Body.Statements);
    }

    [Fact]
    public void Preserves_values_and_positions_in_source_order()
    {
        const string source = "proc main() { print(7 + 3); 9; }";

        ProgramNode program = ParserRunner.Parse(source);

        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(
            Assert.Single(program.Declarations));

        IReadOnlyList<Statement> statements = procedure.Body.Statements;

        Assert.Equal(2, statements.Count);

        PrintStatement print = Assert.IsType<PrintStatement>(statements[0]);
        Assert.Equal(14, print.Position);

        BinaryExpression addition = Assert.IsType<BinaryExpression>(print.Expression);
        Assert.Equal(22, addition.Position);
        Assert.Equal(BinaryOperator.Add, addition.Operator);

        IntegerLiteralExpression left = Assert.IsType<IntegerLiteralExpression>(addition.Left);
        Assert.Equal(20, left.Position);
        Assert.Equal(7, left.Value);

        IntegerLiteralExpression right = Assert.IsType<IntegerLiteralExpression>(addition.Right);
        Assert.Equal(24, right.Position);
        Assert.Equal(3, right.Value);

        ExpressionStatement expression = Assert.IsType<ExpressionStatement>(statements[1]);
        IntegerLiteralExpression literal = Assert.IsType<IntegerLiteralExpression>(expression.Expression);

        Assert.Equal(28, literal.Position);
        Assert.Equal(9, literal.Value);
    }

    [Fact]
    public void Tracks_statement_start_separately_from_operator_position()
    {
        ProgramNode program = ParserRunner.Parse("proc main() { (2 + 3); }");
        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(Assert.Single(program.Declarations));
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(procedure.Body.Statements));

        Assert.Equal(14, statement.Position);
        Assert.Equal(17, statement.Expression.Position);
    }

    [Fact]
    public void Builds_read_expressions_without_requesting_input()
    {
        const string source = "proc main() { readInt(); print(readInt()); }";

        ProgramNode program = ParserRunner.Parse(source);

        ProcedureDeclaration procedure = Assert.IsType<ProcedureDeclaration>(
            Assert.Single(program.Declarations));

        IReadOnlyList<Statement> statements = procedure.Body.Statements;

        Assert.Equal(2, statements.Count);

        ExpressionStatement expression = Assert.IsType<ExpressionStatement>(statements[0]);
        ReadIntegerExpression firstRead = Assert.IsType<ReadIntegerExpression>(expression.Expression);

        Assert.Equal(14, firstRead.Position);

        PrintStatement print = Assert.IsType<PrintStatement>(statements[1]);
        Assert.Equal(25, print.Position);

        ReadIntegerExpression secondRead = Assert.IsType<ReadIntegerExpression>(print.Expression);
        Assert.Equal(31, secondRead.Position);
    }
}