using Vard.Chopper;

namespace Vard.Objects;

public class ObjectParser(List<Token> tokens)
{
    private int _pos;

    private Token Current => tokens[Math.Min(_pos, tokens.Count - 1)];

    private Token Peek(int offset = 1) => tokens[Math.Min(_pos + offset, tokens.Count - 1)];

    private Expr ParseExpr() => ParseOr();

    private Token Advance()
    {
        var token = Current;
        if (token.Type != TokenType.Eof)
        {
            _pos++;
        }
        return token;
    }

    private Token Expect(TokenType type, string? text = null)
    {
        if (Current.Type != type || (text != null && Current.Text != text))
        {
            throw new CompileError(
                $"Expected '{text ?? type.ToString()}', got {Describe(Current)}",
                Current.Line
            );
        }
        return Advance();
    }

    private static string Describe(Token token) =>
        token.Type == TokenType.Eof ? "end of file" : $"'{token.Text}'";

    private static int ParseInt(Token token) =>
        int.TryParse(token.Text, out var n)
            ? n
            : throw new CompileError($"Number '{token.Text}' is too big", token.Line);

    public List<Stmt> ParseProgram()
    {
        var list = new List<Stmt>();
        while (Current.Type != TokenType.Eof)
        {
            list.Add(ParseStatement());
        }

        return list;
    }

    private Stmt ParseStatement()
    {
        if (Current is { Type: TokenType.Word, Text: "print" })
        {
            return ParsePrint();
        }

        if (Current.Type == TokenType.Word && Peek() is { Type: TokenType.Symbol, Text: "=" })
        {
            return ParseAssign();
        }

        return ParseVariable();
    }

    private VariableStmt ParseVariable()
    {
        var isMutable = false;

        if (Current is { Type: TokenType.Word, Text: "mut" })
        {
            Advance();
            isMutable = true;
        }

        var typeToken = Expect(TokenType.Word);
        TypeRange? range = null;
        if (Current is { Type: TokenType.Symbol, Text: "[" })
        {
            Advance();
            var minToken = Expect(TokenType.Number);
            Expect(TokenType.Range);
            var maxToken = Expect(TokenType.Number);
            Expect(TokenType.Symbol, "]");

            range = new TypeRange(ParseInt(minToken), ParseInt(maxToken));
        }

        var nameToken = Expect(TokenType.Word);
        Expect(TokenType.Symbol, "=");
        var value = ParseExpr();
        Expect(TokenType.Symbol, ";");

        return new VariableStmt(
            range,
            isMutable,
            typeToken.Text,
            nameToken.Text,
            value,
            typeToken.Line
        );
    }

    private AssignStmt ParseAssign()
    {
        var nameToken = Expect(TokenType.Word);
        Expect(TokenType.Symbol, "=");
        var value = ParseExpr();
        Expect(TokenType.Symbol, ";");

        return new AssignStmt(nameToken.Text, value, nameToken.Line);
    }

    private PrintStmt ParsePrint()
    {
        var printToken = Expect(TokenType.Word, "print");
        Expect(TokenType.Symbol, "(");
        var value = ParseExpr();
        Expect(TokenType.Symbol, ")");
        Expect(TokenType.Symbol, ";");

        return new PrintStmt(value, printToken.Line);
    }

    private Expr ParseOr()
    {
        var left = ParseAnd();

        while (Current is { Type: TokenType.Word, Text: "or" })
        {
            var op = Advance();
            var right = ParseAnd();
            left = new BinaryExpr(left, op.Text, right, op.Line);
        }

        return left;
    }

    private Expr ParseAnd()
    {
        var left = ParseEquality();

        while (Current is { Type: TokenType.Word, Text: "and" })
        {
            var op = Advance();
            var right = ParseEquality();
            left = new BinaryExpr(left, op.Text, right, op.Line);
        }

        return left;
    }

    private Expr ParseEquality()
    {
        var left = ParseComparison();

        while (Current is { Type: TokenType.Word, Text: "is" })
        {
            var isToken = Advance();
            var op = "is";

            if (Current is { Type: TokenType.Word, Text: "not" })
            {
                Advance();
                op = "is not";
            }

            var right = ParseComparison();
            left = new BinaryExpr(left, op, right, isToken.Line);
        }

        return left;
    }

    private Expr ParseComparison()
    {
        var left = ParseAddSub();

        while (Current is { Type: TokenType.Symbol, Text: "<" or ">" or "<=" or ">=" })
        {
            var op = Advance();
            var right = ParseAddSub();
            left = new BinaryExpr(left, op.Text, right, op.Line);
        }

        return left;
    }

    private Expr ParseAddSub()
    {
        var left = ParseMulDiv();

        while (Current is { Type: TokenType.Symbol, Text: "+" or "-" })
        {
            var op = Advance();
            var right = ParseMulDiv();
            left = new BinaryExpr(left, op.Text, right, op.Line);
        }

        return left;
    }

    private Expr ParseMulDiv()
    {
        var left = ParseUnary();

        while (Current is { Type: TokenType.Symbol, Text: "*" or "/" })
        {
            var op = Advance();
            var right = ParseUnary();
            left = new BinaryExpr(left, op.Text, right, op.Line);
        }

        return left;
    }

    private Expr ParseUnary()
    {
        if (Current is { Type: TokenType.Symbol, Text: "-" } or { Type: TokenType.Word, Text: "not" })
        {
            var op = Advance();
            var right = ParseUnary();
            return new UnaryExpr(op.Text, right, op.Line);
        }

        return ParsePrimary();
    }

    private Expr ParsePrimary()
    {
        if (Current is { Type: TokenType.Symbol, Text: "(" })
        {
            Advance();
            var inner = ParseExpr();
            Expect(TokenType.Symbol, ")");
            return inner;
        }

        var token = Advance();

        return token switch
        {
            { Type: TokenType.Number } => new NumberExpr(ParseInt(token), token.Line),
            { Type: TokenType.String } => new StringExpr(token.Text, token.Line),
            { Type: TokenType.Word, Text: "true" } => new BoolExpr(true, token.Line),
            { Type: TokenType.Word, Text: "false" } => new BoolExpr(false, token.Line),
            { Type: TokenType.Word } => new IdentifierExpr(token.Text, token.Line),
            _ => throw new CompileError($"Unexpected {Describe(token)}", token.Line),
        };
    }
}
