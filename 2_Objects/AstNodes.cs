namespace Vard.Objects;

public abstract record AstNode(int Line);

public abstract record Expression(int Line) : AstNode(Line);
public record NumberExpression(int Value, int Line) : Expression(Line);
public record StringExpression(string Value, int Line) : Expression(Line);
public record IdentifierExpression(string Name, int Line) : Expression(Line);

public abstract record Statement(int Line) : AstNode(Line);
public record VariableStatement(bool IsMutable, string TypeName, string Name, Expression Initializer, int Line) : Statement(Line);