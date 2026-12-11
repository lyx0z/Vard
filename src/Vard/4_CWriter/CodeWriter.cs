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

    private static string WriteStmt(Stmt stmt, Dictionary<string, string> types) =>
        stmt switch
        {
            VariableStmt v => WriteVariable(v, types),
            AssignStmt a => $"{a.Name} = {WriteExpr(a.Value)};",
            PrintStmt p => WritePrint(p, types),
            _ => throw new CompileError($"Can't write {stmt.GetType().Name} to C yet", stmt.Line),
        };

    private static string WriteVariable(VariableStmt v, Dictionary<string, string> types)
    {
        var cType = v.TypeName switch
        {
            "int" => "int",
            "string" => "const char*",
            _ => throw new CompileError($"Unknown type '{v.TypeName}'", v.Line),
        };
        types[v.Name] = v.TypeName;
        return $"{cType} {v.Name} = {WriteExpr(v.Initializer)};";
    }

    private static string WritePrint(PrintStmt p, Dictionary<string, string> types)
    {
        var format = TypeOf(p.Value, types) == "int" ? "%d" : "%s";
        return $"printf(\"{format}\\n\", {WriteExpr(p.Value)});";
    }

    private static string TypeOf(Expr expr, Dictionary<string, string> types) =>
        expr switch
        {
            NumberExpr => "int",
            StringExpr => "string",
            IdentifierExpr id => types.TryGetValue(id.Name, out var type)
                ? type
                : throw new CompileError($"Unknown variable '{id.Name}'", id.Line),
            _ => throw new CompileError(
                $"Can't figure out the type of {expr.GetType().Name}",
                expr.Line
            ),
        };

    private static string WriteExpr(Expr expr) =>
        expr switch
        {
            NumberExpr n => n.Value.ToString(),
            StringExpr s => $"\"{s.Value.Replace("\\", "\\\\").Replace("\n", "\\n")}\"",
            IdentifierExpr id => id.Name,
            _ => throw new CompileError($"Can't write {expr.GetType().Name} to C yet", expr.Line),
        };
}
