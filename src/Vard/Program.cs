using System.ComponentModel;
using System.Diagnostics;
using Vard;
using Vard.Chopper;
using Vard.CWriter;
using Vard.Objects;
using Vard.Rules;

if (args is not ["run", var path])
{
    Console.Error.WriteLine("Usage: vard run <file.vrd>");
    return 1;
}

var tempC = Path.Combine(Path.GetTempPath(), $"vard_{Guid.NewGuid():N}.c");
var tempBin = Path.ChangeExtension(tempC, OperatingSystem.IsWindows() ? ".exe" : null);

try
{
    var code = File.ReadAllText(path);
    var tokens = TextChopper.Chop(code);
    var parser = new ObjectParser(tokens);
    var program = parser.ParseProgram();

    var rules = new Rules();
    rules.NameMap(program);

    File.WriteAllText(tempC, CodeWriter.Write(program));

    var gccInfo = new ProcessStartInfo("gcc")
    {
        ArgumentList = { tempC, "-o", tempBin },
        UseShellExecute = false,
        RedirectStandardError = true,
    };
    using (var gcc = Process.Start(gccInfo)!)
    {
        var gccErrors = gcc.StandardError.ReadToEnd();
        gcc.WaitForExit();

        if (gcc.ExitCode != 0)
        {
            Console.Error.Write(gccErrors);
            return 1;
        }
    }

    using var app = Process.Start(new ProcessStartInfo(tempBin) { UseShellExecute = false })!;
    app.WaitForExit();
    return app.ExitCode;
}
catch (IOException e)
{
    Console.Error.WriteLine($"Error: {e.Message}");
    return 1;
}
catch (CompileError e)
{
    Console.Error.WriteLine($"Error: {e.Message}");
    return 1;
}
catch (Win32Exception)
{
    Console.Error.WriteLine("Error: Could not start gcc. Is it installed?");
    return 1;
}
finally
{
    File.Delete(tempC);
    File.Delete(tempBin);
}
