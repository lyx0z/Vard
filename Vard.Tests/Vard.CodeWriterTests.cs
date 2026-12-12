using Vard.Chopper;
using Vard.CWriter;
using Vard.Objects;

namespace Vard.Tests;

public class CodeWriterTests
{
    private static string Write(string code)
    {
        var tokens = TextChopper.Chop(code);
        var program = new ObjectParser(tokens).ParseProgram();
        return CodeWriter.Write(program);
    }

    [Fact]
    public void Header_IncludesBoolAndStringHeaders()
    {
        var c = Write("int x = 1;");

        Assert.Contains("#include <stdbool.h>", c);
        Assert.Contains("#include <string.h>", c);
    }

    [Fact]
    public void Variables_ImmutableAreConst_MutableAreNot()
    {
        var c = Write("""
            bool a = true;
            mut bool b = false;
            int x = 1;
            mut int y = 2;
            string s = "hi";
            mut string t = "yo";
            """);

        Assert.Contains("const bool a = true;", c);
        Assert.Contains("    bool b = false;", c);
        Assert.Contains("const int x = 1;", c);
        Assert.Contains("    int y = 2;", c);
        Assert.Contains("const char* const s = \"hi\";", c);
        Assert.Contains("    const char* t = \"yo\";", c);
    }

    [Fact]
    public void BinaryExpr_IsWrappedInParens()
    {
        var c = Write("int x = 1 + 2 * 3;");

        Assert.Contains("const int x = (1 + (2 * 3));", c);
    }

    [Fact]
    public void WordOperators_MapToC()
    {
        var c = Write("bool b = not true and 1 is 2 or 3 is not 4;");

        Assert.Contains("const bool b = (((!true) && (1 == 2)) || (3 != 4));", c);
    }

    [Fact]
    public void UnaryMinus_IsWrapped()
    {
        var c = Write("int x = -5;");

        Assert.Contains("const int x = (-5);", c);
    }

    [Fact]
    public void StringEquality_UsesStrcmp()
    {
        var c = Write("""
            string a = "x";
            bool same = a is "x";
            bool diff = a is not "y";
            """);

        Assert.Contains("const bool same = (strcmp(a, \"x\") == 0);", c);
        Assert.Contains("const bool diff = (strcmp(a, \"y\") != 0);", c);
    }

    [Fact]
    public void Print_PicksFormatByExpressionType()
    {
        var c = Write("""
            int x = 1;
            print(x + 1);
            print("hi");
            print(x > 0);
            """);

        Assert.Contains("printf(\"%d\\n\", (x + 1));", c);
        Assert.Contains("printf(\"%s\\n\", \"hi\");", c);
        Assert.Contains("printf(\"%s\\n\", ((x > 0)) ? \"true\" : \"false\");", c);
    }
}
