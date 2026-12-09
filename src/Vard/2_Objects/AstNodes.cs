namespace Vard.Objects;

public abstract record AstNode(int Line);

public abstract record Expr(int Line) : AstNode(Line);

public record NumberExpr(int Value, int Line) : Expr(Line);

public record StringExpr(string Value, int Line) : Expr(Line);

public record IdentifierExpr(string Name, int Line) : Expr(Line);

public record PrintStmt(Expr Value, int Line) : Stmt(Line);

public record TypeRange(int min, int max);

public abstract record Stmt(int Line) : AstNode(Line);

public record VariableStmt(
    TypeRange? range,
    bool IsMutable,
    string TypeName,
    string Name,
    Expr Initializer,
    int Line
) : Stmt(Line);

public record AssignStmt(string Name, Expr Value, int Line) : Stmt(Line);
