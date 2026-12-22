namespace Execution;

internal sealed record BuiltInFunction(int? ParameterCount, Func<int[], int> Invoke)
{
    private static readonly Dictionary<string, BuiltInFunction> Functions = new(StringComparer.Ordinal)
    {
        ["abs"] = new(1, arguments => Math.Abs(arguments[0])),
        ["min"] = new(null, arguments => arguments.Min()),
        ["max"] = new(null, arguments => arguments.Max()),
    };

    public static BuiltInFunction? Find(string name)
    {
        return Functions.GetValueOrDefault(name);
    }

    public bool Accepts(int count)
    {
        return ParameterCount.HasValue ? count == ParameterCount.Value : count > 0;
    }
}