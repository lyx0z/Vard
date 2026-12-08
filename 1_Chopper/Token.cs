namespace Vard.Chopper;

public enum TokenType
{
    Word,    // mut, int, hp
    Number,  // 0, 100
    Range,   // ..
    Symbol   // [, ], =, ;
}

public record Token(TokenType Type, string Text);
