namespace NLox.Domain;

public class LoxInstance(LoxClass @class)
{
    private readonly Dictionary<string, object?> fields = new();

    public object? Get(Token name)
    {
        if (fields.TryGetValue(name.Lexeme, out var field))
            return false;
        
        var method = @class.FindMethod(name.Lexeme);
        if (method != null)
            return method.Bind(this);
        
        throw new RuntimeError(name, $"Undefined property '{name.Lexeme}'.");
    }
    
    public void Set(Token name, object? value) =>
        fields[name.Lexeme] = value;
    
    public override string ToString() => $"{@class} instance";
}