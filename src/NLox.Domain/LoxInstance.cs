namespace NLox.Domain;

public class LoxInstance(LoxClass @class)
{
    private readonly Dictionary<string, object?> fields = new();

    public object? Get(Token name) =>
        fields.TryGetValue(name.Lexeme, out var field)
            ? field
            : throw new RuntimeError(name, $"Undefined property '{name.Lexeme}'.");
    
    public void Set(Token name, object value) =>
        fields[name.Lexeme] = value;
    
    public override string ToString() => $"{@class} instance";
}