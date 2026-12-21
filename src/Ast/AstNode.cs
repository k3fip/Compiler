namespace Ast;

public abstract class AstNode
{
    protected AstNode(int position)
    {
        Position = position;
    }

    public int Position { get; }

    public abstract void Accept(IAstVisitor visitor);
}