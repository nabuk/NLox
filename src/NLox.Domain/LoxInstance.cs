namespace NLox.Domain;

public class LoxInstance(LoxClass @class)
{
    public override string ToString() => $"{@class} instance";
}