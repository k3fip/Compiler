using System;
using System.Linq.Expressions;

namespace Ast;

public sealed class IntegerLiteralExpression : Expression
{
    public IntegerLiteralExpression(int position, int value)
        : base(position)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}