namespace NLox.Domain;

public sealed class LoxFunction(Stmt.Function declaration, EnvironmentScope closure) : ILoxCallable
{
    public int Arity => declaration.Parameters.Count;

    public LoxFunction Bind(LoxInstance instance)
    {
        var environment = new EnvironmentScope(closure);
        environment.Define("this", instance);
        return new LoxFunction(declaration, environment);
    }
    
    public object? Call(Interpreter interpreter, IReadOnlyList<object?> arguments)
    {
        var environment = new EnvironmentScope(closure);

        foreach (var pair in declaration.Parameters.Zip(arguments))
            environment.Define(pair.First.Lexeme, pair.Second);

        try
        {
            interpreter.ExecuteBlock(declaration.Body, environment);
        }
        catch (Return e)
        {
            return e.Value;
        }
        
        return null;
    }

    public override string ToString() => $"<fn {declaration.Name.Lexeme}>";
}