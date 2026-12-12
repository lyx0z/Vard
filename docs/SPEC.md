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

Math keeps ranges: if both sides of `+`, `-` or `*` are ranged, the result
is too, so it can go straight into a ranged variable. `/` is unranged for now.

```vard
int[0..10] a = 4;
int[0..10] b = 6;
int[0..20] sum = a + b;   // ok: 0..20
int[0..50] area = a * b;  // error: 0..100 doesn't fit inside 0..50
```

### Range Operators (`..` and `..<`)
One bracketed range syntax works everywhere: types, loops, array indexing and
slicing.
- `..` is **inclusive**: `[0..4]` is 0, 1, 2, 3, 4.
- `..<` is **exclusive** at the top: `[0..<4]` is 0, 1, 2, 3. Use it with
  lengths to avoid off-by-one bugs. In a type, `int[0..<10]` means `int[0..9]`.

```vard
int[1..6] dice = 4;               // 1 to 6, both included
for i in [0..<names.length] { }   // stops before length
string head = code[0..<3];        // first 3 chars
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

### Word Operators (`is`, `is not`, `and`, `or`, `not`)
`=` is only for assignment. Equality and boolean logic use words, and `is`
supports chained value checks (planned). Ordering comparisons keep their
symbols: `<`, `>`, `<=`, `>=`. `is` works on `int`, `bool` and `string`
(strings compare by text), but both sides must have the same type.

Precedence, loosest first: `or`, `and`, `is` / `is not`, `<` `>` `<=` `>=`,
`+` `-`, `*` `/`, then unary `-` and `not`. Parentheses override it.

```vard
if status is "Dead" or "Stunned" {
    print("Cannot act");
}

if found and hp is not 0 {
    print("Ready");
}

if hp > 0 and hp <= 20 {
    print("Low HP");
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
`for` iterates over a bracketed range. The loop variable gets the range as its
type, so `i` below is `int[0..4]`. That lets the compiler prove array indexing
is in bounds (see Fixed-Size Arrays). Leave out the variable for a plain repeat
loop.

```vard
for i in [0..4] {                  // i is int[0..4]
    print(i);
}

for i in [0..<tokens.length] { ... } // exclusive end

for [1..3] {                       // no variable: runs 3 times
    print("Hit!");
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

## 4. Collections & Structs

Vard has no OOP: no classes, interfaces or inheritance. Data is plain arrays,
lists, structs and (later) hash tables.

### Fixed-Size Arrays
Arrays have a fixed length and compile to plain stack-allocated C arrays.
Element types can be ranged. The length is known at compile time, so indexing
with a ranged int that fits is proven safe before the program runs.

```vard
int[0..100][] scores = [10, 85, 92, 40];  // length 4

for i in [0..<scores.length] {
    print(scores[i]);   // ok: i is int[0..3], scores has 4 slots
}

int[0..9] slot = 7;
print(scores[slot]);    // error: slot can be up to 9, scores has 4 slots
```

### Growable Lists (`List<T>`)
Lists grow at runtime. In C each list is a small struct (`data`, `length`,
`capacity`) plus helpers like `add(x)`. A list's length is only known at
runtime, so list indexing can't be proven at compile time.

### Plain Structs
Structs group data, with no methods or inheritance. They are constructed
without `new` and work with collections and pipelines (`it.hp`).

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

### Dictionaries & HashSets (later)
Built on a small C hash-table helper. `HashSet<T>` reuses the same table with
no values. Syntax sketch, not final:

```vard
mut Dictionary<string, int> stock = [];
stock["potion"] = 3;

mut HashSet<string> seen = [];
seen.add("Kael");
```

### Strings, Chars & Slicing
- `string` uses double quotes (`"abc"`), `char` uses single quotes (`'a'`).
- Ranges are reused for slicing (`[start..<end]`); `.length` and `[i]` for indexing.

```vard
char quote = '"';
string slice = code[start..<i];
int len = code.length;

if code[i] is '\n' {
    line = line + 1;
}
```

---

## 5. Pipelines (`->` and `it`)

LINQ-style queries over arrays and lists. Stages chain with `->`, and `it` is
the current element, so there is no lambda syntax.

```vard
int passed = scores -> where(it > 50) -> count();
int total  = prices -> select(it * 2) -> sum();
bool wiped = players -> all(it.hp is 0);
```

### Loop Fusion
The compiler fuses the whole pipeline into one plain C `for` loop. No
closures, no function pointers, no lazy iterator objects.

```c
// int total = prices -> where(it > 10) -> select(it * 2) -> sum();
int total = 0;
for (int _i = 0; _i < prices_len; _i++) {
    int _v0 = prices[_i];
    if (!(_v0 > 10)) continue;
    int _v1 = _v0 * 2;
    total += _v1;
}
```

### Stages
- **Intermediate (v1):** `where(...)`, `select(...)`, `take(n)`, `skip(n)`
- **Terminal (v1):** `sum()`, `count()`, `any(...)`, `all(...)`, `first()`,
  `min()`, `max()`. None of them need an output array or `malloc`.
- **Later:** `toList()`, `sort()`, `distinct()`

In v1 every pipeline ends with a terminal stage.

### Pipeline Rules
- Stages only take pure expressions: no `print`, no assignments.
- Stages are inline only. They can't be stored in a variable or passed
  around as standalone lambdas.
- Each stage's `it` gets a fresh C name (`_v0`, `_v1`), so it never shadows
  an outer variable.
- **Range narrowing (future):** `where(it > 10)` on `int[0..100]` elements
  gives `int[11..100]` elements.

---

## 6. Compiler Pipeline

```text
.vrd ──▶ [ 1_Chopper ] ──▶ [ 2_Objects ] ──▶ [ 3_Rules ] ──▶ [ 4_CWriter ] ──▶ gcc
           (Lexer)          (Parser/AST)      (Semantics)     (C codegen)
```

1. **`1_Chopper` (Done):** `TextChopper.Chop(string code)` -> `List<Token>` (`Word`, `Number`, `Range`, `String`, `Symbol`, `Eof`) with line numbers, `_` identifiers, `//` comment skipping and errors on unterminated strings.
2. **`2_Objects` (In Progress):** Parses tokens into AST nodes: declarations, assignments, `print(...)`, and expressions (`BoolExpr`, `UnaryExpr`, `BinaryExpr`) by precedence climbing.
3. **`3_Rules` (In Progress):** Semantic analysis. Done: known types (`int`, `string`, `bool`), duplicate names, declared-before-use, `mut` on reassignment, operator types, range validity (`min <= max`, ints only), literal range bounds, range-into-range copies (an unranged int can't go into a ranged one) and range math for `+` / `-` / `*`. Planned: `freeze`, ranges through `/`, negative range bounds, unit tags, access checks, exhaustive `switch`.
4. **`4_CWriter` (Working):** Emits C, which `gcc` compiles and `vard run` executes. Immutable variables become `const`, every operator is parenthesized, and string `is` uses `strcmp`.

---

## Milestones
1. `if` / `while` / `for` loops (with `..` and `..<`); expressions are done
2. Fixed-size arrays (compile-time index checks)
3. Growable lists
4. `->` pipelines (terminal stages first)
5. Plain structs
6. Dictionaries & HashSets

---

## Open Questions
Decisions still open while `3_Rules` grows:
- **`->` does three jobs:** `switch` branches, `watch` actions and
  pipelines. `watch scores -> any(it is 0) -> print("x")` is ambiguous: is
  `print` the action or another stage?
- **Empty collections:** what do `first()`, `min()` and `max()` return on an
  empty array or list?
- **Unprovable indexes:** indexing an array with an unranged int, or any
  list: compile error, runtime check, or both?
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
- [ ] `string` indexing (`code[i]`), slicing (`code[start..<i]`), and `.length`
- [ ] Functions with `only[...]` / `except[...]`, comma-separated parameters, `return`
- [ ] `is` / `and` / `or`, `if / else`, `while`, and `for i in [..]` loops
- [ ] Basic stdlib hooks: `read_file(path)` and `print(text)`
