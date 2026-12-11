using Vard.Objects;

namespace Vard.Rules;

public record DeclaredVar(string TypeName, bool IsMutable, TypeRange? Range);
