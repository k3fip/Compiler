using System.Runtime.CompilerServices;

using Ast;

namespace Execution;

/// <summary>
///  Проверяет объявления и обращения к именам до первого вызова main.
/// </summary>
internal sealed class ProgramValidator
{
    private readonly Dictionary<string, ProcedureDeclaration> _procedures = new(StringComparer.Ordinal);
    private readonly Stack<Dictionary<string, bool>> _scopes = new();

    public IReadOnlyDictionary<string, ProcedureDeclaration> Validate(ProgramNode program)
    {
        // Сначала собираем все сигнатуры, чтобы разрешить вызовы до объявления.
        foreach (ProcedureDeclaration procedure in program.Declarations)
        {
            if (BuiltInFunction.Find(procedure.Name) is not null)
            {
                throw new SemanticException(
                    $"Built-in function '{procedure.Name}' cannot be redefined",
                    procedure.Position);
            }

            if (!_procedures.TryAdd(procedure.Name, procedure))
            {
                throw new SemanticException($"Duplicate function '{procedure.Name}'", procedure.Position);
            }
        }

        foreach (ProcedureDeclaration procedure in _procedures.Values)
        {
            ValidateProcedure(procedure);
        }

        return _procedures;
    }

    private void ValidateProcedure(ProcedureDeclaration procedure)
    {
        _scopes.Push(new Dictionary<string, bool>(StringComparer.Ordinal));
        foreach (Parameter parameter in procedure.Parameters)
        {
            Declare(parameter.Name, parameter.Position, false);
        }

        bool hasReturn = ValidateBlock(procedure.Body, procedure.ReturnsValue);
        if (procedure.ReturnsValue && !hasReturn)
        {
            throw new SemanticException($"Function '{procedure.Name}' must return a value", procedure.Position);
        }

        _scopes.Pop();
    }

    private bool ValidateBlock(BlockStatement block, bool returnsValue)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new SemanticException("Block nesting is too deep", block.Position);
        }

        bool hasReturn = false;
        foreach (Statement statement in block.Statements)
        {
            switch (statement)
            {
                case VariableDeclarationStatement declaration:
                    ValidateExpression(declaration.Initializer);
                    Declare(declaration.Name, declaration.Position, declaration.IsConstant);
                    break;
                case AssignmentStatement assignment:
                    if (IsConstant(assignment.Name, assignment.Position))
                    {
                        throw new SemanticException(
                            $"Cannot assign to constant '{assignment.Name}'",
                            assignment.Position);
                    }

                    ValidateExpression(assignment.Value);
                    break;
                case ReturnStatement result:
                    ValidateReturn(result, returnsValue);
                    hasReturn = true;
                    break;
                case BlockStatement nested:
                    _scopes.Push(new Dictionary<string, bool>(StringComparer.Ordinal));
                    hasReturn |= ValidateBlock(nested, returnsValue);
                    _scopes.Pop();
                    break;
                case PrintStatement print:
                    ValidateExpression(print.Expression);
                    break;
                case ExpressionStatement expression:
                    ValidateExpression(expression.Expression, false);
                    break;
            }
        }

        return hasReturn;
    }

    private void Declare(string name, int position, bool isConstant)
    {
        if (!_scopes.Peek().TryAdd(name, isConstant))
        {
            throw new SemanticException($"Duplicate variable '{name}'", position);
        }
    }

    private bool IsConstant(string name, int position)
    {
        foreach (Dictionary<string, bool> scope in _scopes)
        {
            if (scope.TryGetValue(name, out bool isConstant))
            {
                return isConstant;
            }
        }

        throw new SemanticException($"Unknown variable '{name}'", position);
    }

    private void ValidateReturn(ReturnStatement statement, bool returnsValue)
    {
        if (statement.Value is null)
        {
            if (returnsValue)
            {
                throw new SemanticException("Function must return a value", statement.Position);
            }

            return;
        }

        if (!returnsValue)
        {
            throw new SemanticException("Procedure cannot return a value", statement.Position);
        }

        ValidateExpression(statement.Value);
    }

    private void ValidateExpression(Expression expression, bool valueRequired = true)
    {
        Stack<Expression> pending = new();
        pending.Push(expression);
        while (pending.TryPop(out Expression? current))
        {
            switch (current)
            {
                case VariableExpression variable:
                    IsConstant(variable.Name, variable.Position);
                    break;
                case UnaryExpression unary:
                    pending.Push(unary.Operand);
                    break;
                case BinaryExpression binary:
                    pending.Push(binary.Right);
                    pending.Push(binary.Left);
                    break;
                case CallExpression call:
                    ValidateCall(call, valueRequired || current != expression);
                    for (int i = call.Arguments.Count - 1; i >= 0; --i)
                    {
                        pending.Push(call.Arguments[i]);
                    }

                    break;
            }
        }
    }

    private void ValidateCall(CallExpression call, bool valueRequired)
    {
        BuiltInFunction? builtIn = BuiltInFunction.Find(call.Name);
        if (builtIn is not null)
        {
            if (!builtIn.Accepts(call.Arguments.Count))
            {
                throw new SemanticException($"Invalid argument count for '{call.Name}'", call.Position);
            }

            return;
        }

        if (!_procedures.TryGetValue(call.Name, out ProcedureDeclaration? procedure))
        {
            throw new SemanticException($"Unknown function '{call.Name}'", call.Position);
        }

        if (procedure.Parameters.Count != call.Arguments.Count)
        {
            throw new SemanticException(
                $"Expected {procedure.Parameters.Count} arguments for '{call.Name}'",
                call.Position);
        }

        if (valueRequired && !procedure.ReturnsValue)
        {
            throw new SemanticException($"Procedure '{call.Name}' has no result", call.Position);
        }
    }
}