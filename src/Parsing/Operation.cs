namespace Parsing;

/// <summary>
///  Операции стекового интерпретатора Step.
/// </summary>
public enum Operation
{
    Push,
    Read,
    Print,
    Discard,
    Negate,
    Add,
    Subtract,
    Multiply,
    Divide,
    Remainder,
    Power,
}