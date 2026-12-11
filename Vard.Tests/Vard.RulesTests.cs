using Vard;
using Vard.Chopper;
using Vard.Objects;
using Vard.Rules;

namespace Vard.Tests;

public class RulesTests
{
    private static void Check(string code)
    {
        var tokens = TextChopper.Chop(code);
        var parser = new ObjectParser(tokens);
        var program = parser.ParseProgram();
        new RuleChecker().Check(program);
    }

    [Fact]
    public void ValidProgram_PassesWithoutErrors()
    {
        var code = """
            int[0..100] hp = 100;
            int[0..50] half = 25;
            mut int[0..100] current = half;
            current = 75;
            string name = "Vard";
            print(current);
            print(name);
            print(42);
            """;

        var ex = Record.Exception(() => Check(code));
        Assert.Null(ex);
    }

    [Fact]
    public void DuplicateVariable_Throws()
    {
        var code = """
            int x = 1;
            int x = 2;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("already declared", ex.Message);
    }

    [Fact]
    public void RangeOnString_Throws()
    {
        var code = """
            string[0..10] s = "nope";
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("cannot have a range", ex.Message);
    }

    [Fact]
    public void BackwardsRange_Throws()
    {
        var code = """
            int[100..0] cursed = 50;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("min cannot be greater than max", ex.Message);
    }

    [Theory]
    [InlineData(101)]
    [InlineData(9)]
    public void LiteralOutOfRange_Throws(int badValue)
    {
        var code = $"int[10..100] hp = {badValue};";

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("out of range [10..100]", ex.Message);
    }

    [Fact]
    public void TypeMismatch_StringIntoInt_Throws()
    {
        var code = """
            int x = "hello";
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("expected 'int', got 'string'", ex.Message);
    }

    [Fact]
    public void TypeMismatch_IntIntoString_Throws()
    {
        var code = """
            string s = 123;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("expected 'string', got 'int'", ex.Message);
    }

    [Fact]
    public void ReassignImmutableVariable_Throws()
    {
        var code = """
            int hp = 100;
            hp = 50;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot reassign immutable variable 'hp'", ex.Message);
    }

    [Fact]
    public void ReassignOutOfRangeLiteral_Throws()
    {
        var code = """
            mut int[0..10] x = 1;
            x = 99;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Value 99 is out of range [0..10]", ex.Message);
    }

    [Fact]
    public void ReassignUnknownVariable_Throws()
    {
        var code = """
            ghost = 10;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Unknown variable 'ghost'", ex.Message);
    }

    [Fact]
    public void SelfReferenceOnDeclaration_Throws()
    {
        var code = """
            int a = a;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Unknown variable 'a'", ex.Message);
    }

    [Fact]
    public void UnrangedIntIntoRangedInt_Throws()
    {
        var code = """
            int raw = 50;
            int[0..100] hp = raw;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot fit unranged 'raw' into [0..100]", ex.Message);
    }

    [Fact]
    public void WiderRangeIntoNarrowerRange_Throws()
    {
        var code = """
            int[0..200] boss_hp = 150;
            int[0..100] player_hp = boss_hp;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Range [0..200] of 'boss_hp' doesn't fit inside [0..100]", ex.Message);
    }

    [Fact]
    public void VariableTypeMismatch_Throws()
    {
        var code = """
            string s = "hi";
            int n = s;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("'s' is 'string', expected 'int'", ex.Message);
    }

    [Fact]
    public void PrintUnknownVariable_Throws()
    {
        var code = """
            print(ghost);
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Unknown variable 'ghost'", ex.Message);
    }
}
