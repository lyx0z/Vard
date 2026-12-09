namespace Vard.Chopper;

public enum TokenType
{
    Word,    // mut, int, hp
    Number,  // 0, 100
    Range,   // ..
    Symbol,  // [, ], =, ;
    String,
    Eof      // always the last token
}

public record Token(TokenType Type, string Text, int Line);
