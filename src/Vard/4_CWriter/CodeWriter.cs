using System.Text;
using Vard.Objects;

namespace Vard.CWriter;

public static class CodeWriter
{
    public static string Write(List<Stmt> program)
    {
        var types = new Dictionary<string, string>();
        var sb = new StringBuilder();

        sb.AppendLine("#include <stdio.h>");
        sb.AppendLine("#include <stdbool.h>");
        sb.AppendLine("#include <string.h>");
        sb.AppendLine();
        sb.AppendLine("int main(void) {");

        foreach (var stmt in program)
        {
            sb.Append("    ");
            sb.AppendLine(WriteStmt(stmt, types));
        }

        sb.AppendLine("    return 0;");
        sb.AppendLine("}");

        return sb.ToString();
    }

    private static string WriteStmt(Stmt stmt, Dictionary<string, string> types) => stmt switch
    {
        VariableStmt v => WriteVariable(v, types),
        AssignStmt a => $"{a.Name} = {WriteExpr(a.Value, types)};",
        PrintStmt p => WritePrint(p, types),
        _ => throw new CompileError($"Can't write {stmt.GetType().Name} to C yet", stmt.Line)
    };

    private static string WriteVariable(VariableStmt v, Dictionary<string, string> types)
    {
        // Immutable Vard variables become C consts. For strings the pointer itself is const too.
        var cType = (v.TypeName, v.IsMutable) switch
        {
            ("int", true) => "int",
            ("int", false) => "const int",
            ("bool", true) => "bool",
            ("bool", false) => "const bool",
            ("string", true) => "const char*",
            ("string", false) => "const char* const",
            _ => throw new CompileError($"Unknown type '{v.TypeName}'", v.Line)
        };
        var value = WriteExpr(v.Initializer, types);
        types[v.Name] = v.TypeName;
        return $"{cType} {v.Name} = {value};";
    }

    private static string WritePrint(PrintStmt p, Dictionary<string, string> types)
    {
        var value = WriteExpr(p.Value, types);
        return TypeOf(p.Value, types) switch
        {
            "int" => $"printf(\"%d\\n\", {value});",
            "string" => $"printf(\"%s\\n\", {value});",
            "bool" => $"printf(\"%s\\n\", ({value}) ? \"true\" : \"false\");",
            var type => throw new CompileError($"Can't print a '{type}'", p.Line)
        };
    }

    // 3_Rules already rejected bad types, so this only answers "what C type is this?".
    private static string TypeOf(Expr expr, Dictionary<string, string> types) => expr switch
    {
        NumberExpr => "int",
        StringExpr => "string",
        BoolExpr => "bool",
        IdentifierExpr id => types.TryGetValue(id.Name, out var type)
            ? type
            : throw new CompileError($"Unknown variable '{id.Name}'", id.Line),
        UnaryExpr { Op: "-" } => "int",
        UnaryExpr { Op: "not" } => "bool",
        BinaryExpr { Op: "+" or "-" or "*" or "/" } => "int",
        BinaryExpr => "bool",
        _ => throw new CompileError($"Can't figure out the type of {expr.GetType().Name}", expr.Line)
    };

    private static string WriteExpr(Expr expr, Dictionary<string, string> types) => expr switch
    {
        NumberExpr n => n.Value.ToString(),
        StringExpr s => $"\"{s.Value.Replace("\\", "\\\\").Replace("\n", "\\n")}\"",
        BoolExpr b => b.Value ? "true" : "false",
        IdentifierExpr id => id.Name,
        UnaryExpr u => $"({WriteUnaryOp(u)}{WriteExpr(u.Right, types)})",
        BinaryExpr b => WriteBinary(b, types),
        _ => throw new CompileError($"Can't write {expr.GetType().Name} to C yet", expr.Line)
    };

    private static string WriteUnaryOp(UnaryExpr u) => u.Op switch
    {
        "-" => "-",
        "not" => "!",
        _ => throw new CompileError($"Unknown operator '{u.Op}'", u.Line)
    };

    private static string WriteBinary(BinaryExpr b, Dictionary<string, string> types)
    {
        var left = WriteExpr(b.Left, types);
        var right = WriteExpr(b.Right, types);

        // C's == on strings compares pointers, not text, so use strcmp instead.
        if (b.Op is "is" or "is not" && TypeOf(b.Left, types) == "string")
        {
            var cmp = b.Op == "is" ? "==" : "!=";
            return $"(strcmp({left}, {right}) {cmp} 0)";
        }

        var op = b.Op switch
        {
            "+" or "-" or "*" or "/" or "<" or ">" or "<=" or ">=" => b.Op,
            "is" => "==",
            "is not" => "!=",
            "and" => "&&",
            "or" => "||",
            _ => throw new CompileError($"Unknown operator '{b.Op}'", b.Line)
        };
        return $"({left} {op} {right})";
    }
}
