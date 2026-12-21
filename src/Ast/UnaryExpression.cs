using System;
using System.Linq.Expressions;

namespace Ast;

public sealed class UnaryExpression : Expression
{
    public UnaryExpression(int position, UnaryOperator @operator, Expression operand)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(operand);

        Operator = @operator;
        Operand = operand;
    }

    public UnaryOperator Operator { get; }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}