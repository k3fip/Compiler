namespace Ast;

public sealed class CallExpression : Expression
{
    public CallExpression(int position, string name, IReadOnlyList<Expression> arguments)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(arguments);

        Name = name;
        Arguments = Array.AsReadOnly(arguments.ToArray());
    }

    public string Name { get; }

    public IReadOnlyList<Expression> Arguments { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}