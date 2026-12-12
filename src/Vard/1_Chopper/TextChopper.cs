namespace Vard.Chopper;

public static class TextChopper
{
    public static List<Token> Chop(string code)
    {
        var tokens = new List<Token>();
        var i = 0;
        var line = 1;

        while (i < code.Length)
        {
            if (char.IsWhiteSpace(code[i]))
            {
                if (code[i] == '\n')
                    line++;
                i++;
                continue;
            }

            if (code[i] == '"')
            {
                var startLine = line;
                i++;
                var start = i;
                while (i < code.Length && code[i] != '"')
                {
                    if (code[i] == '\n')
                        line++;
                    i++;
                }

                if (i >= code.Length)
                {
                    throw new CompileError("Unterminated string", startLine);
                }

                tokens.Add(new Token(TokenType.String, code[start..i], startLine));
                i++;
            }
            else if (char.IsLetter(code[i]) || code[i] == '_')
            {
                var start = i;
                while (i < code.Length && (char.IsLetterOrDigit(code[i]) || code[i] == '_'))
                {
                    i++;
                }

                tokens.Add(new Token(TokenType.Word, code[start..i], line));
            }
            else if (char.IsDigit(code[i]))
            {
                var start = i;
                while (i < code.Length && char.IsDigit(code[i]))
                {
                    i++;
                }

                tokens.Add(new Token(TokenType.Number, code[start..i], line));
            }
            else if (i + 1 < code.Length && code[i] == '.' && code[i + 1] == '.')
            {
                tokens.Add(new Token(TokenType.Range, "..", line));
                i += 2;
            }
            
            else if (i + 1 < code.Length && code[i] is '<' or '>' && code[i + 1] == '=')
            {
                tokens.Add(new Token(TokenType.Symbol, code[i..(i + 2)], line));
                i += 2;
            }

            else if (i + 1 < code.Length && code[i] == '/' && code[i + 1] == '/')
            {
                while (i < code.Length && code[i] != '\n')
                {
                    i++;
                }
            }
            else
            {
                tokens.Add(new Token(TokenType.Symbol, code[i].ToString(), line));
                i++;
            }
        }

        tokens.Add(new Token(TokenType.Eof, "", line));
        return tokens;
    }
}
