namespace Vard.Objects;

public abstract record AstNode(int Line);

// Expressions: things that produce a value
public abstract record Expr(int Line) : AstNode(Line);

public record BoolExpr(bool Value, int Line) : Expr(Line);
public record UnaryExpr(string Op, Expr Right, int Line) : Expr(Line);
public record BinaryExpr(Expr Left, string Op, Expr Right, int Line) : Expr(Line);


public record NumberExpr(int Value, int Line) : Expr(Line);

public record StringExpr(string Value, int Line) : Expr(Line);

public record IdentifierExpr(string Name, int Line) : Expr(Line);

// Statements: things that do something
public abstract record Stmt(int Line) : AstNode(Line);

public record TypeRange(int Min, int Max);

public record VariableStmt(
    TypeRange? Range,
    bool IsMutable,
    string TypeName,
    string Name,
    Expr Initializer,
    int Line
) : Stmt(Line);

public record AssignStmt(string Name, Expr Value, int Line) : Stmt(Line);

public record PrintStmt(Expr Value, int Line) : Stmt(Line);
