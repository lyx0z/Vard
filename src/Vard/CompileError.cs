namespace Vard;

public class CompileError(string message, int line) : Exception($"Line {line}: {message}")
{
    public int Line { get; } = line;
}
