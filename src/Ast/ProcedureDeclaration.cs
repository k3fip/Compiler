using System;

namespace Ast;

public sealed class ProcedureDeclaration : Declaration
{
    public ProcedureDeclaration(int position, string name, BlockStatement body)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(body);

        Name = name;
        Body = body;
    }

    public string Name { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}