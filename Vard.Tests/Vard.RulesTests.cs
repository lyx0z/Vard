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
        Assert.Contains("Cannot fit unranged value into [0..100]", ex.Message);
    }

    [Fact]
    public void WiderRangeIntoNarrowerRange_Throws()
    {
        var code = """
            int[0..200] boss_hp = 150;
            int[0..100] player_hp = boss_hp;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Value range [0..200] doesn't fit inside [0..100]", ex.Message);
    }

    [Fact]
    public void VariableTypeMismatch_Throws()
    {
        var code = """
            string s = "hi";
            int n = s;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("expected 'int', got 'string'", ex.Message);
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

    [Fact]
    public void BoolVariables_PassWithoutErrors()
    {
        var code = """
            bool alive = true;
            mut bool done = false;
            done = not alive;
            print(alive and done);
            """;

        var ex = Record.Exception(() => Check(code));
        Assert.Null(ex);
    }

    [Fact]
    public void MathOnString_Throws()
    {
        var code = """
            int x = 1 + "two";
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Operator '+' needs two ints", ex.Message);
    }

    [Fact]
    public void ComparisonResult_IsBool()
    {
        var code = """
            int x = 1 < 2;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("expected 'int', got 'bool'", ex.Message);
    }

    [Fact]
    public void IsAndIsNot_WorkOnSameTypes()
    {
        var code = """
            bool a = 1 is 1;
            bool b = "x" is not "y";
            bool c = true is false;
            """;

        var ex = Record.Exception(() => Check(code));
        Assert.Null(ex);
    }

    [Fact]
    public void IsOnDifferentTypes_Throws()
    {
        var code = """
            bool a = 1 is "1";
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot compare 'int' and 'string'", ex.Message);
    }

    [Fact]
    public void AndOnInts_Throws()
    {
        var code = """
            bool a = 1 and 2;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Operator 'and' needs two bools", ex.Message);
    }

    [Fact]
    public void MinusOnBool_Throws()
    {
        var code = """
            int x = -true;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot use '-' on 'bool'", ex.Message);
    }

    [Fact]
    public void NotOnInt_Throws()
    {
        var code = """
            bool b = not 5;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot use 'not' on 'int'", ex.Message);
    }

    [Fact]
    public void RangedMath_FitsInRange()
    {
        var code = """
            int[0..100] x = 2 + 3;
            int[5..10] a = 7;
            int[0..5] b = 2;
            int[0..10] diff = a - b;
            int[0..50] area = a * b;
            """;

        var ex = Record.Exception(() => Check(code));
        Assert.Null(ex);
    }

    [Fact]
    public void RangedMath_OutOfRange_Throws()
    {
        var code = """
            int[0..10] a = 4;
            int[0..10] b = 6;
            int[0..50] product = a * b;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Value range [0..100] doesn't fit inside [0..50]", ex.Message);
    }

    [Fact]
    public void Division_IsUnranged()
    {
        var code = """
            int[0..10] x = 10 / 2;
            """;

        var ex = Assert.Throws<CompileError>(() => Check(code));
        Assert.Contains("Cannot fit unranged value into [0..10]", ex.Message);
    }
}
