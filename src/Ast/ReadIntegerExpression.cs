using System;
using System.Linq.Expressions;

namespace Ast;

public sealed class ReadIntegerExpression : Expression
{
    public ReadIntegerExpression(int position)
        : base(position)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}