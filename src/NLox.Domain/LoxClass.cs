namespace NLox.Domain;

public class LoxClass(string name) : ILoxCallable
{
    public int Arity => 0;
    
    public object? Call(Interpreter interpreter, IReadOnlyList<object?> arguments)
    {
        var instance = new LoxInstance(this);
        return instance;
    }
    
    public override string ToString() => name;
}