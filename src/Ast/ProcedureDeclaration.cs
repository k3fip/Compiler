namespace Ast;

public sealed class ProcedureDeclaration : Declaration
{
    public ProcedureDeclaration(int position, string name, BlockStatement body)
        : this(position, name, [], false, body)
    {
    }

    public ProcedureDeclaration(
        int position,
        string name,
        IReadOnlyList<Parameter> parameters,
        bool returnsValue,
        BlockStatement body)
        : base(position)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(body);

        Name = name;
        Parameters = Array.AsReadOnly(parameters.ToArray());
        ReturnsValue = returnsValue;
        Body = body;
    }

    public string Name { get; }

    public IReadOnlyList<Parameter> Parameters { get; }

    public bool ReturnsValue { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}