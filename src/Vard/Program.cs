using Vard;
using Vard.Chopper;
using Vard.Objects;

var path = args.Length > 0 ? args[0] : "examples/hello.vrd";

try
{
    var code = File.ReadAllText(path);
    var tokens = TextChopper.Chop(code);
    var parser = new ObjectParser(tokens);
    var program = parser.ParseProgram();

    foreach (var line in program)
    {
        Console.WriteLine(line);
    }
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine($"Error: Could not find file '{path}'");
}
catch (CompileError e)
{
    Console.Error.WriteLine($"Error: {e.Message}");
}