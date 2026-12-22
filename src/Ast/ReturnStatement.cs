namespace Ast;

public sealed class ReturnStatement : Statement
{
    public ReturnStatement(int position, Expression? value)
        : base(position)
    {
        Value = value;
    }

    public Expression? Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}