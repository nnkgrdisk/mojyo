namespace Mojyo.Runtime;

public class Environment
{
    private readonly Dictionary<string, object?> _values = new();
    private readonly Environment? _parent;

    public Environment(Environment? parent = null) => _parent = parent;

    public void Define(string name, object? value) => _values[name] = value;

    public object? Get(string name)
    {
        if (_values.TryGetValue(name, out var v)) return v;
        if (_parent != null) return _parent.Get(name);
        throw new Exception($"未定义变量 '{name}'");
    }

    public void Assign(string name, object? value)
    {
        if (_values.ContainsKey(name)) { _values[name] = value; return; }
        if (_parent != null) { _parent.Assign(name, value); return; }
        throw new Exception($"未定义变量 '{name}'");
    }
}