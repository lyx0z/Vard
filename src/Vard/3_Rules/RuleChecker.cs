using Vard.Objects;

namespace Vard.Rules;

public class RuleChecker
{
    private readonly Dictionary<string, DeclaredVar> _vars = new();

    private record ExprInfo(string TypeName, TypeRange? Range);

    public void Check(List<Stmt> list)
    {
        foreach (var i in list)
        {
            switch (i)
            {
                case VariableStmt v:
                    if (_vars.ContainsKey(v.Name))
                    {
                        throw new CompileError($"Variable '{v.Name}' is already declared", v.Line);
                    }

                    if (v.TypeName is not ("int" or "string" or "bool"))
                    {
                        throw new CompileError($"Unknown type '{v.TypeName}'", v.Line);
                    }

                    if (v.Range != null)
                    {
                        if (v.TypeName != "int")
                        {
                            throw new CompileError($"Type '{v.TypeName}' cannot have a range", v.Line);
                        }

                        if (v.Range.Min > v.Range.Max)
                        {
                            throw new CompileError(
                                $"Invalid range [{v.Range.Min}..{v.Range.Max}]: min cannot be greater than max",
                                v.Line
                            );
                        }
                    }

                    CheckValue(v.Initializer, v.TypeName, v.Range);
                    _vars.Add(v.Name, new DeclaredVar(v.TypeName, v.IsMutable, v.Range));
                    break;
                case AssignStmt a:
                    if (!_vars.TryGetValue(a.Name, out var target))
                    {
                        throw new CompileError($"Unknown variable '{a.Name}'", a.Line);
                    }

                    if (!target.IsMutable)
                    {
                        throw new CompileError($"Cannot reassign immutable variable '{a.Name}'", a.Line);
                    }

                    CheckValue(a.Value, target.TypeName, target.Range);
                    break;
               
                case PrintStmt p:
                    GetExprInfo(p.Value);
                    break;

            }
        }
    }

    private void CheckValue(Expr value, string expectedType, TypeRange? expectedRange)
    {
        var actual = GetExprInfo(value);

        if (actual.TypeName != expectedType)
        {
            throw new CompileError(
                $"Type mismatch: expected '{expectedType}', got '{actual.TypeName}'",
                value.Line
            );
        }

        if (expectedRange != null)
        {
            if (actual.Range == null)
            {
                throw new CompileError(
                    $"Cannot fit unranged value into [{expectedRange.Min}..{expectedRange.Max}]",
                    value.Line
                );
            }

            if (actual.Range.Min < expectedRange.Min || actual.Range.Max > expectedRange.Max)
            {
                var message = actual.Range.Min == actual.Range.Max
                    ? $"Value {actual.Range.Min} is out of range [{expectedRange.Min}..{expectedRange.Max}]"
                    : $"Value range [{actual.Range.Min}..{actual.Range.Max}] doesn't fit inside [{expectedRange.Min}..{expectedRange.Max}]";
                throw new CompileError(message, value.Line);
            }
        }
    }


    private ExprInfo GetExprInfo(Expr expr)
    {
        switch (expr)
        {
            case NumberExpr n:
                return new ExprInfo("int", new TypeRange(n.Value, n.Value));

            case StringExpr:
                return new ExprInfo("string", null);

            case BoolExpr:
                return new ExprInfo("bool", null);

            case IdentifierExpr id:
                if (!_vars.TryGetValue(id.Name, out var v))
                    throw new CompileError($"Unknown variable '{id.Name}'", id.Line);
                return new ExprInfo(v.TypeName, v.Range);

            case UnaryExpr u:
                var right = GetExprInfo(u.Right);
                if (u.Op == "-")
                {
                    if (right.TypeName != "int")
                        throw new CompileError($"Cannot use '-' on '{right.TypeName}'", u.Line);
                    var flipped = right.Range != null
                        ? new TypeRange(-right.Range.Max, -right.Range.Min)
                        : null;
                    return new ExprInfo("int", flipped);
                }

                if (u.Op == "not")
                {
                    if (right.TypeName != "bool")
                        throw new CompileError($"Cannot use 'not' on '{right.TypeName}'", u.Line);
                    return new ExprInfo("bool", null);
                }

                throw new CompileError($"Unknown operator '{u.Op}'", u.Line);

            case BinaryExpr b:
                var l = GetExprInfo(b.Left);
                var r = GetExprInfo(b.Right);

                if (b.Op is "+" or "-" or "*" or "/")
                {
                    if (l.TypeName != "int" || r.TypeName != "int")
                        throw new CompileError($"Operator '{b.Op}' needs two ints", b.Line);
                    return new ExprInfo("int", MathRange(b.Op, l.Range, r.Range));
                }

                if (b.Op is "<" or ">" or "<=" or ">=")
                {
                    if (l.TypeName != "int" || r.TypeName != "int")
                        throw new CompileError($"Operator '{b.Op}' needs two ints", b.Line);
                    return new ExprInfo("bool", null);
                }

                if (b.Op is "is" or "is not")
                {
                    if (l.TypeName != r.TypeName)
                        throw new CompileError($"Cannot compare '{l.TypeName}' and '{r.TypeName}'", b.Line);
                    return new ExprInfo("bool", null);
                }

                if (b.Op is "and" or "or")
                {
                    if (l.TypeName != "bool" || r.TypeName != "bool")
                        throw new CompileError($"Operator '{b.Op}' needs two bools", b.Line);
                    return new ExprInfo("bool", null);
                }

                throw new CompileError($"Unknown operator '{b.Op}'", b.Line);

            default:
                throw new CompileError("Unknown expression", expr.Line);
        }
    }

    // Interval math: if both sides have a known range, the result does too.
    private static TypeRange? MathRange(string op, TypeRange? l, TypeRange? r)
    {
        if (l == null || r == null)
            return null;

        switch (op)
        {
            case "+":
                return new TypeRange(l.Min + r.Min, l.Max + r.Max);
            case "-":
                return new TypeRange(l.Min - r.Max, l.Max - r.Min);
            case "*":
                int[] corners = [l.Min * r.Min, l.Min * r.Max, l.Max * r.Min, l.Max * r.Max];
                return new TypeRange(corners.Min(), corners.Max());
            default:
                return null; // '/' stays unranged for now
        }
    }

}
