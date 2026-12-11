using Vard.Objects;

namespace Vard.Rules;

public class RuleChecker
{
    private readonly Dictionary<string, DeclaredVar> _vars = new();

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

                    if (v.TypeName is not ("int" or "string"))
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
                    if (p.Value is IdentifierExpr id && !_vars.ContainsKey(id.Name))
                    {
                        throw new CompileError($"Unknown variable '{id.Name}'", id.Line);
                    }
                    break;
            }
        }
    }

    private void CheckValue(Expr value, string expectedType, TypeRange? expectedRange)
    {
        switch (value)
        {
            case NumberExpr n:
                if (expectedType != "int")
                {
                    throw new CompileError($"Type mismatch: expected '{expectedType}', got 'int'", n.Line);
                }

                if (expectedRange != null && (n.Value < expectedRange.Min || n.Value > expectedRange.Max))
                {
                    throw new CompileError(
                        $"Value {n.Value} is out of range [{expectedRange.Min}..{expectedRange.Max}]",
                        n.Line
                    );
                }

                break;
            case StringExpr s:
                if (expectedType != "string")
                {
                    throw new CompileError($"Type mismatch: expected '{expectedType}', got 'string'", s.Line);
                }

                break;
            case IdentifierExpr id:
                if (!_vars.TryGetValue(id.Name, out var source))
                {
                    throw new CompileError($"Unknown variable '{id.Name}'", id.Line);
                }

                if (source.TypeName != expectedType)
                {
                    throw new CompileError(
                        $"Type mismatch: '{id.Name}' is '{source.TypeName}', expected '{expectedType}'",
                        id.Line
                    );
                }

                if (expectedRange != null)
                {
                    if (source.Range == null)
                    {
                        throw new CompileError(
                            $"Cannot fit unranged '{id.Name}' into [{expectedRange.Min}..{expectedRange.Max}]",
                            id.Line
                        );
                    }

                    if (source.Range.Min < expectedRange.Min || source.Range.Max > expectedRange.Max)
                    {
                        throw new CompileError(
                            $"Range [{source.Range.Min}..{source.Range.Max}] of '{id.Name}' doesn't fit inside [{expectedRange.Min}..{expectedRange.Max}]",
                            id.Line
                        );
                    }
                }

                break;
        }
    }
}
