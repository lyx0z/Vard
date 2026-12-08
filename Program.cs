using Vard.Chopper;

var code = File.ReadAllText("Examples/hello.vrd");
var chopper = new Chopper();
var tokens = chopper.Chop(code);

foreach (var token in tokens)
{
    Console.WriteLine(token);
}