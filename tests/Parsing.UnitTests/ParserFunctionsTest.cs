using Ast;

using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserFunctionsTest
{
    [Fact]
    public void Preserves_signature_and_return_expression()
    {
        const string source = "func f(x: int, y: int): int { return x; } proc main() { return; }";

        ProgramNode program = ParserRunner.Parse(source);

        ProcedureDeclaration function = Assert.IsType<ProcedureDeclaration>(program.Declarations[0]);
        Assert.True(function.ReturnsValue);
        Assert.Equal("f", function.Name);
        Assert.Equal(["x", "y"], function.Parameters.Select(parameter => parameter.Name));

        ReturnStatement result = Assert.IsType<ReturnStatement>(Assert.Single(function.Body.Statements));
        Assert.Equal("x", Assert.IsType<VariableExpression>(result.Value).Name);

        ProcedureDeclaration main = Assert.IsType<ProcedureDeclaration>(program.Declarations[1]);
        Assert.False(main.ReturnsValue);
        Assert.Empty(main.Parameters);
        Assert.Null(Assert.IsType<ReturnStatement>(Assert.Single(main.Body.Statements)).Value);
    }

    [Fact]
    public void Distinguishes_declarations_assignments_and_calls()
    {
        const string source = "proc main() { const n: int = 1; var x: int = 2; { x = f(n, g()); } }";

        ProgramNode program = ParserRunner.Parse(source);

        ProcedureDeclaration main = Assert.IsType<ProcedureDeclaration>(Assert.Single(program.Declarations));
        IReadOnlyList<Statement> statements = main.Body.Statements;
        VariableDeclarationStatement constant = Assert.IsType<VariableDeclarationStatement>(statements[0]);
        Assert.True(constant.IsConstant);
        Assert.Equal("n", constant.Name);
        Assert.Equal(1, Assert.IsType<IntegerLiteralExpression>(constant.Initializer).Value);
        Assert.False(Assert.IsType<VariableDeclarationStatement>(statements[1]).IsConstant);

        BlockStatement block = Assert.IsType<BlockStatement>(statements[2]);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(Assert.Single(block.Statements));
        Assert.Equal("x", assignment.Name);
        CallExpression call = Assert.IsType<CallExpression>(assignment.Value);
        Assert.Equal("f", call.Name);
        Assert.Equal("n", Assert.IsType<VariableExpression>(call.Arguments[0]).Name);
        CallExpression nested = Assert.IsType<CallExpression>(call.Arguments[1]);
        Assert.Equal("g", nested.Name);
        Assert.Empty(nested.Arguments);
    }
}