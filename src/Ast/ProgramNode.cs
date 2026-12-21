using System;
using System.Collections.Generic;

namespace Ast;

public sealed class ProgramNode : AstNode
{
    public ProgramNode(int position, IReadOnlyList<Declaration> declarations)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(declarations);
        Declarations = declarations;
    }

    public IReadOnlyList<Declaration> Declarations { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}