# Vard Language & Compiler Cheat Sheet

## Goal & Philosophy
- **Language:** Vard (`.vrd`), statically typed, type-on-the-left syntax, zero boilerplate.
- **Compiler:** Built from scratch in modern C# (.NET 10) with no external parser generators.
- **Endgame (Self-Hosting):** Build Stage 0 in C#, then rewrite the compiler kernel in `.vrd` itself.
- **Code Style:** Clean, idiomatic, readable C#—no premature micro-optimizations or enterprise over-engineering.

---

## Compiler Pipeline
```text
.vrd source ──▶ [ 1_Chopper ] ──▶ [ 2_Objects ] ──▶ [ Validator ] ──▶ [ Backend ]
                   (Lexer)           (Parser)        (Semantics)       (Codegen)
```
1. **`1_Chopper` (Done):** `TextChopper.Chop(string code)` -> `List<Token>` (`Word`, `Number`, `Range`, `String`, `Symbol`) with `int Line`, `_` identifiers, `//` comment skipping, and fail-fast exceptions on unterminated strings.
2. **`2_Objects` (Active):** Parses flat tokens into structured AST objects.
3. **`Validator` (Planned):** Enforces mutability, types, and range bounds (`int[0..100]`).
4. **`Backend` (Planned):** Executes or compiles Vard code.

---

## Vard Syntax & Core Concepts

### 1. Variables & Native Ranged Types
Immutable by default; `mut` required to reassign. Ranges (`..`) are built into numeric types.
```text
string title = "Vard";
mut int count = 0;
mut int[0..100] hp = 100;
```

### 2. Functions & `except[...]` / `only[...]` Visibility
Functions use `except[...]` (private whitelist) or `only[...]` (public blacklist) for access control, type-first return types, and **comma-less** `Type Name` parameters:
```text
// Strictly private (private except what's listed -> empty = nobody)
except[] List<Token> Chop(string code int startLine) {
    ...
}

// Scoped private (private except to listed modules/types)
except[Parser] Token Peek(List<Token> tokens int index) {
    ...
}

// Public with exclusions (public to everything except what's listed)
only[External] void DebugDump() {
    ...
}

// Strictly public (public to everything -> empty = no exclusions)
only[] void Main() {
    ...
}
```

### 3. Structs, Enums & Lists
Plain data types with no `new` keyword needed to construct, plus angle-bracket generic lists (`List<T>`):
```text
enum TokenType {
    Word,
    Number,
    Range,
    String,
    Symbol
}

struct Token {
    TokenType type;
    string text;
    int line;
}

mut List<Token> tokens = [];
tokens.add(Token(TokenType.Range, "..", 2));
```

### 4. Strings, Chars & Range Slicing
- `string` uses double quotes (`"abc"`), `char` uses single quotes (`'a'`).
- Reuses `..` for slicing and `.length` / `[i]` for indexing:
```text
char quote = '"';
string slice = code[start..i];
int len = code.length;
```

### 5. Control Flow (No Mandatory Parens)
```text
if code[i] == '\n' {
    line = line + 1;
} else if code[i] == '"' {
    // ...
} else {
    // ...
}

while i < code.length {
    i = i + 1;
}

for idx in 0..tokens.length {
    print(tokens[idx].text);
}
```

---

## Self-Hosting Kernel Checklist
Minimum features Vard needs before rewriting `1_Chopper` & `2_Objects` in `.vrd`:
- [ ] Primitives: `int`, `bool`, `char`, `string`, `void`
- [ ] `mut` vs immutable bindings
- [ ] `enum` and `struct` definitions + field access (`tok.line`)
- [ ] `List<T>` with `.add()`, `[i]` indexing, and `.length`
- [ ] `string` indexing (`code[i]`), slicing (`code[start..i]`), and `.length`
- [ ] `except[...]` / `only[...]` functions + comma-less parameters + `return`
- [ ] `if / else if / else`, `while`, and `for ..` loops
- [ ] Basic stdlib hooks: `read_file(path)` and `print(text)`
