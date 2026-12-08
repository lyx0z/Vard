namespace Vard.Chopper;

public class Chopper
{
    public List<Token> Chop(string code)
    {
        var tokens = new List<Token>();
        var i = 0;

        while (i < code.Length)
        {
            if (char.IsWhiteSpace(code[i]))
            {
                i++;
                continue;
            }

            if (char.IsLetter(code[i]))
            {
                var start = i;
                while (char.IsLetterOrDigit(code[i]) || code[i] == '_')
                {
                    i++;
                }

                tokens.Add(new Token(TokenType.Word, code[start..i]));
            }
            else if (char.IsDigit(code[i]))
            {
                var start = i;
                while (i < code.Length && char.IsDigit(code[i]))
                {
                    i++;
                }

                tokens.Add(new Token(TokenType.Number, code[start..i]));
            }
            else if (i + 1 < code.Length && code[i] == '.' && code[i + 1] == '.')
            {
                tokens.Add(new Token(TokenType.Range, ".."));
                i += 2;
            }
            else
            {
                tokens.Add(new Token(TokenType.Symbol, code[i].ToString()));
                i++;
            }
        }

        return tokens;
    }
}