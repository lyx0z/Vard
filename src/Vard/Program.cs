using Vard;
using Vard.Chopper;
using Vard.Objects;

var code = "mut int hp = 100;";

try
{
    var tokens = TextChopper.Chop(code);
    var parser = new ObjectParser(tokens);
    var variable = parser.ParseVariable();

    Console.WriteLine(variable);
}
catch (CompileError e)
{
    Console.Error.WriteLine($"Error: {e.Message}");
}
