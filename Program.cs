using Vard._1_Chopper;
using Vard.Chopper;

var code = File.ReadAllText("Examples/hello.vrd");
var chopper = new TextChopper();
var tokens = TextChopper.Chop(code);

foreach (var token in tokens)
{
    Console.WriteLine(token);
}