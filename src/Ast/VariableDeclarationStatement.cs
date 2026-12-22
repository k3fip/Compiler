namespace Ast;

public sealed class VariableDeclarationStatement : Statement
{
    public VariableDeclarationStatement(
        int position,
        string name,
        bool isConstant,
        Expression initializer)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(initializer);

        Name = name;
        IsConstant = isConstant;
        Initializer = initializer;
    }

    public string Name { get; }

    public bool IsConstant { get; }

    public Expression Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}