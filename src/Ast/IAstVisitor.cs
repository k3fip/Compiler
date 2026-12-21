namespace Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(ProcedureDeclaration node);

    void Visit(BlockStatement node);

    void Visit(PrintStatement node);

    void Visit(ExpressionStatement node);

    void Visit(IntegerLiteralExpression node);

    void Visit(ReadIntegerExpression node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);
}