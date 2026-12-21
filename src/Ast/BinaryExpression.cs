using System;
using System.Linq.Expressions;

namespace Ast;

public sealed class BinaryExpression : Expression
{
    public BinaryExpression(
        int position,
        BinaryOperator @operator,
        Expression left,
        Expression right)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        Operator = @operator;
        Left = left;
        Right = right;
    }

    public BinaryOperator Operator { get; }

    public Expression Left { get; }

    public Expression Right { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}