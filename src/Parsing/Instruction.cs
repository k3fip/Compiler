namespace Parsing;

/// <summary>
///  Команда в постфиксной записи. Позиция указывает на соответствующую лексему.
/// </summary>
public readonly record struct Instruction(Operation Operation, int Position, int Value = 0);