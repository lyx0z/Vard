using Vard.Chopper;

namespace Vard.Objects;

public class ObjectParser(List<Token> tokens)
{
    private int _pos;

    private Token Current => tokens[Math.Min(_pos, tokens.Count - 1)];

    private Token Peek(int offset = 1) => tokens[Math.Min(_pos + offset, tokens.Count - 1)];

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

    private Expr ParsePrimary()
    {
        var token = Advance();

        return token.Type switch
        {
            TokenType.Number => int.TryParse(token.Text, out var n)
                ? new NumberExpr(n, token.Line)
                : throw new CompileError($"Number '{token.Text}' is too big", token.Line),
            TokenType.String => new StringExpr(token.Text, token.Line),
            TokenType.Word => new IdentifierExpr(token.Text, token.Line),
            _ => throw new CompileError($"Unexpected {Describe(token)}", token.Line),
        };
    }

    public VariableStmt ParseVariable()
    {
        var isMutable = false;

        if (Current is { Type: TokenType.Word, Text: "mut" })
        {
            Advance();
            isMutable = true;
        }

        var typeToken = Expect(TokenType.Word);
        TypeRange? Range = null;
        if (Current is { Type: TokenType.Symbol, Text: "[" })
        {
            Advance();
            var minToken = Expect(TokenType.Number);
            Expect(TokenType.Range);
            var maxToken = Expect(TokenType.Number);
            Expect(TokenType.Symbol, "]");

            var min = int.Parse(minToken.Text);
            var max = int.Parse(maxToken.Text);
            Range = new TypeRange(min, max);
        }

        var nameToken = Expect(TokenType.Word);
        Expect(TokenType.Symbol, "=");
        var value = ParsePrimary();
        Expect(TokenType.Symbol, ";");

        return new VariableStmt(
            Range,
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
        var value = ParsePrimary();
        Expect(TokenType.Symbol, ";");

        return new AssignStmt(nameToken.Text, value, nameToken.Line);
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

    public List<Stmt> ParseProgram()
    {
        var list = new List<Stmt>();
        while (Current.Type != TokenType.Eof)
        {
            list.Add(ParseStatement());
        }

        return list;
    }

    private PrintStmt ParsePrint()
    {
        var printToken = Expect(TokenType.Word, "print");
        Expect(TokenType.Symbol, "(");
        var value = ParsePrimary();
        Expect(TokenType.Symbol, ")");
        Expect(TokenType.Symbol, ";");

        return new PrintStmt(value, printToken.Line);
    }
}
