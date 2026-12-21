using System;
using System.Linq.Expressions;

namespace Ast;

public sealed class ExpressionStatement : Statement
{
    public ExpressionStatement(int position, Expression expression)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(expression);
        Expression = expression;
    }

    public Expression Expression { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}