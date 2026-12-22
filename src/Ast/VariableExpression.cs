namespace Ast;

public sealed class VariableExpression : Expression
{
    public VariableExpression(int position, string name)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(name);

        Name = name;
    }

    public string Name { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}