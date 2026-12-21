namespace Ast;

public abstract class Statement : AstNode
{
    protected Statement(int position)
        : base(position)
    {
    }
}