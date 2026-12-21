namespace Ast;

public abstract class Expression : AstNode
{
    protected Expression(int position)
        : base(position)
    {
    }
}