namespace Ast;

public sealed class BlockStatement : Statement
{
    public BlockStatement(int position, IReadOnlyList<Statement> statements)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(statements);
        Statements = Array.AsReadOnly(statements.ToArray());
    }

    public IReadOnlyList<Statement> Statements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}