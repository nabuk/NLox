namespace NLox.Domain;

public class LoxClass(string name, IReadOnlyDictionary<string, LoxFunction> methods) : ILoxCallable
{
    public int Arity => 0;
    
    public object? Call(Interpreter interpreter, IReadOnlyList<object?> arguments)
    {
        var instance = new LoxInstance(this);
        return instance;
    }

    public LoxFunction? FindMethod(string methodName) =>
        methods.GetValueOrDefault(methodName);
    
    public override string ToString() => name;
}