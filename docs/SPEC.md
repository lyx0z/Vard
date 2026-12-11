# Vard Language Specification (v1)

Vard is a statically typed language that compiles to C. It is built around
**explicit data control** and **plain-English readability**, with no runtime
overhead.

## Goal & Philosophy
- **Language:** Vard (`.vrd`), statically typed, type-on-the-left syntax, zero boilerplate.
- **Compiler:** Built from scratch in modern C# (.NET 10) with no external parser generators.
- **Endgame (Self-Hosting):** Build Stage 0 in C#, then rewrite the compiler kernel in `.vrd` itself.
- **Code Style:** Clean, idiomatic, readable C#. No premature micro-optimizations or enterprise over-engineering.

---

## 1. Variables & Data Control

### Immutable by Default (`mut` / `freeze`)
Variables are immutable by default. `mut` allows reassignment. `freeze name;`
permanently locks a `mut` variable from that line onward, checked at compile time.

```vard
int max_hp = 100;

mut int[0..100] hp = 100;
if hard_mode {
    hp = 50;
}
freeze hp;

hp = 10; // error: hp is frozen
```

### Ranged Integers (`int[min..max]`)
Integers can carry compile-time bounds. A smaller range widens into a larger
one without a cast, and a ranged int can safely index a fixed-size collection.

```vard
int[0..9] index = 3;
int[0..100] wide = index; // ok: 0..9 fits inside 0..100
```

### Unit-Tagged Integers (`int<unit>`)
A unit tag stops you from mixing integers that mean different things.

```vard
int<hp> heal = 20;
int<gold> price = 50;

mut int<hp> hp = 80;
hp = hp + heal;  // ok
hp = hp + price; // error: cannot add int<gold> to int<hp>
```

### File-Level Access (`only` / `except`)
Visibility is controlled by file name. `only[...]` allows just the listed
files; `except[...]` allows every file but the listed ones. Empty brackets
give the two extremes.

```vard
only[] int secret = 1;                    // private: no other file
only[CombatTests] mut int debug_hp = 100; // private + one friend
except[UI] void reset_state() { ... }     // public, but not to UI
except[] int max_hp = 100;                // public: every file
```

---

## 2. Plain-English Conditions & Control Flow

### Word Operators (`is`, `is not`, `and`, `or`)
`=` is only for assignment. Equality and boolean logic use words, and `is`
supports chained value checks.

```vard
if status is "Dead" or "Stunned" {
    print("Cannot act");
}

if found and hp is not 0 {
    print("Ready");
}
```

### Parenthesis-Free Conditions
`if`, `else` and `while` take no parentheses around the condition.

```vard
if hp is 0 {
    print("Defeated");
} else {
    print("Still standing");
}

while hp is not 0 {
    hp = hp - 10;
}
```

### Range `for` Loops
`for` iterates directly over a `..` range.

```vard
for i in 0..10 {
    print(i);
}
```

### Arrow `switch`
Branches use `->`, `else` is the fallback, and there is no `break;`.

```vard
switch hp {
    100  -> print("Full health");
    0    -> print("Defeated");
    else -> print("In combat");
}
```

---

## 3. Types, Functions & Tooling

### Exhaustive `enum`s
Enums (`enum Status { Alive, Dead, Stunned }`) restrict a variable to a fixed
set of named values, so typos become compile errors and every `switch` must
handle all cases.

```vard
enum Status { Alive, Dead, Stunned }

mut Status status = Status.Alive;

if status is Dead { ... }  // type is known, so the prefix is optional

switch status {
    Alive -> print("Fighting");
    Dead  -> print("Game over");
}   // error: Stunned is not handled
```

### Multi-Return Values
Functions can return several values and unpack them directly, with no wrapper
struct.

```vard
(int, bool) find_boss(string name) {
    if name is "Isshin" or "Owl" {
        return 100, true;
    }
    return 0, false;
}

(int boss_hp, bool found) = find_boss("Isshin");
```

### `watch` Triggers
A `watch` runs an action whenever its condition becomes true. The compiler
inserts the check after every assignment to the watched variable.

```vard
watch hp is 0 -> print("Shinobi Execution");
watch boss_hp is 0 -> print("Victory");
```

### String Interpolation
Expressions inside `{}` in a string literal compile to type-safe C `printf`
calls.

```vard
print("{hero} hits {boss} for {damage} dmg! ({boss_hp} HP left)");
print("HP: {hp}/{max_hp}");
```

### Built-in `test` Blocks
Inline test blocks, Zig-style. They pair with `only[Tests]` to reach private
state.

```vard
only[Tests] int[0..100] apply_damage(int[0..100] hp, int dmg) { ... }

test "combat math" {
    int[0..100] left = apply_damage(100, 30);
    assert(left is 70);
}
```

---

## 4. Structs, Lists & Strings

### Structs & Lists
Plain data types, constructed without `new`, plus angle-bracket generic
lists (`List<T>`).

```vard
enum TokenType { Word, Number, Range, String, Symbol }

struct Token {
    TokenType type;
    string text;
    int line;
}

mut List<Token> tokens = [];
tokens.add(Token(TokenType.Range, "..", 2));
```

### Strings, Chars & Slicing
- `string` uses double quotes (`"abc"`), `char` uses single quotes (`'a'`).
- `..` is reused for slicing; `.length` and `[i]` for indexing.

```vard
char quote = '"';
string slice = code[start..i];
int len = code.length;

if code[i] is '\n' {
    line = line + 1;
}
```

---

## 5. Compiler Pipeline

```text
.vrd ──▶ [ 1_Chopper ] ──▶ [ 2_Objects ] ──▶ [ 3_Rules ] ──▶ [ 4_CWriter ] ──▶ gcc
           (Lexer)          (Parser/AST)      (Semantics)     (C codegen)
```

1. **`1_Chopper` (Done):** `TextChopper.Chop(string code)` -> `List<Token>` (`Word`, `Number`, `Range`, `String`, `Symbol`, `Eof`) with line numbers, `_` identifiers, `//` comment skipping and errors on unterminated strings.
2. **`2_Objects` (In Progress):** Parses tokens into AST nodes: declarations, assignments, `print(...)`.
3. **`3_Rules` (In Progress):** Semantic analysis. Done: known types (`int`, `string`), duplicate names, declared-before-use, `mut` on reassignment, range validity (`min <= max`, ints only), literal range bounds, and range-into-range copies (an unranged int can't go into a ranged one). Planned: `freeze`, range arithmetic, unit tags, access checks, exhaustive `switch`.
4. **`4_CWriter` (Working):** Emits C, which `gcc` compiles and `vard run` executes.

---

## Open Questions
Decisions still open while `3_Rules` grows:
- **`..` inclusive or exclusive?** `int[0..100]` includes 100, but
  `for i in 0..10` and `code[start..i]` usually stop before the end.
- **Chained `or`:** does `if hp is 0 or found` mean `hp is 0 or hp is found`,
  or `(hp is 0) or found`?
- **Range arithmetic:** `hp - dmg` can leave `int[0..100]`. Compile error,
  runtime check, or clamp?
- **`watch`:** fire once when the condition turns true, or after every
  assignment while it stays true?
- **`null`:** not part of the language yet.

---

## Self-Hosting Kernel Checklist
Minimum features Vard needs before rewriting `1_Chopper` & `2_Objects` in `.vrd`:
- [ ] Primitives: `int`, `bool`, `char`, `string`, `void`
- [ ] `mut` vs immutable bindings
- [ ] `enum` and `struct` definitions + field access (`tok.line`)
- [ ] `List<T>` with `.add()`, `[i]` indexing, and `.length`
- [ ] `string` indexing (`code[i]`), slicing (`code[start..i]`), and `.length`
- [ ] Functions with `only[...]` / `except[...]`, comma-separated parameters, `return`
- [ ] `is` / `and` / `or`, `if / else`, `while`, and `for ..` loops
- [ ] Basic stdlib hooks: `read_file(path)` and `print(text)`
