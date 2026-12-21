using System;
using System.Collections.Generic;

namespace Ast;

public sealed class BlockStatement : Statement
{
    public BlockStatement(int position, IReadOnlyList<Statement> statements)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(statements);
        Statements = statements;
    }

    public IReadOnlyList<Statement> Statements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}