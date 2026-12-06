using System.Diagnostics;

namespace NLox.Domain;

public abstract class Expr
{
    public interface IVisitor<out T>
    {
        T VisitBinaryExpr(Binary expr);
        T VisitGroupingExpr(Grouping expr);
        T VisitLiteralExpr(Literal expr);
        T VisitUnaryExpr(Unary expr);
        T VisitVariableExpr(Variable expr);
        T VisitAssignExpr(Assign expr);
        T VisitLogicalExpr(Logical expr);
        T VisitCallExpr(Call expr);
        T VisitGetExpr(Get expr);
        T VisitSetExpr(Set expr);
        T VisitThisExpr(This expr);
    }

    public abstract T Accept<T>(IVisitor<T> visitor);

    public class Binary(Expr left, Token @operator, Expr right) : Expr
    {
        public Expr Left => left;
        public Token Operator => @operator;
        public Expr Right => right;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitBinaryExpr(this);
    }

    public class Grouping(Expr expression) : Expr
    {
        public Expr Expression => expression;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitGroupingExpr(this);
    }

    public class Literal(object? value) : Expr
    {
        public object? Value => value;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitLiteralExpr(this);
    }

    public class Unary(Token @operator, Expr right) : Expr
    {
        public Token Operator => @operator;
        public Expr Right => right;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitUnaryExpr(this);
    }

    public class Variable(Token name) : Expr
    {
        public Token Name => name;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitVariableExpr(this);
    }

    public class Assign(Token name, Expr value) : Expr
    {
        public Token Name => name;
        public Expr Value => value;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitAssignExpr(this);
    }

    public class Logical(Expr left, Token @operator, Expr right) : Expr
    {
        public Expr Left => left;
        public Token Operator => @operator;
        public Expr Right => right;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitLogicalExpr(this);
    }

    public class Call(Expr callee, Token paren, IReadOnlyList<Expr> arguments) : Expr
    {
        public Expr Callee => callee;
        public Token Paren => paren;
        public IReadOnlyList<Expr> Arguments => arguments;

        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitCallExpr(this);
    }

    public class Get(Expr @object, Token name) : Expr
    {
        public Expr Object => @object;
        public Token Name => name;
        
        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitGetExpr(this);
    }

    public class Set(Expr @object, Token name, Expr value) : Expr
    {
        public Expr Object => @object;
        public Token Name => name;
        public Expr Value => value;
        
        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitSetExpr(this);
    }
    
    public class This(Token keyword) : Expr
    {
        public Token Keyword => keyword;
        
        [DebuggerStepThrough]
        public override T Accept<T>(IVisitor<T> visitor) =>
            visitor.VisitThisExpr(this);
    }
}