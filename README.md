<div align="center">

<img src="assets/logo.png" alt="Vard Logo" width="160" />

# Vard

**A custom programming language & compiler written from scratch in C# (.NET 10).**

<img src="assets/tagline.svg" alt="Explicit mutability. Built-in ranged types. Zero boilerplate." width="800" />

![.NET 10](https://img.shields.io/badge/.NET-10-000000?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Compiler-000000?style=for-the-badge&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-In_Progress-000000?style=for-the-badge)

<img src="assets/lang-bar.svg" alt="Languages" />

[Features](#features) · [Syntax](#syntax-preview) · [Architecture](#architecture) · [Roadmap](#roadmap) · [Quick Start](#quick-start)

</div>


---

## Features

**Ranges everywhere.** Bounds live in the type itself. No manual clamping.
The same `[..]` drives loops and array indexes, so the compiler can prove
`scores[i]` is in bounds. `..` is inclusive, `..<` stops before the end.

```cs
mut int[0..100] hp = 100;
for i in [0..<scores.length] { print(scores[i]); }
```

**Pipelines.** LINQ-style queries with `->` and `it`, fused into one plain
C loop at compile time. No closures, no allocations.

```cs
int passed = scores -> where(it > 50) -> count();
```

**Explicit mutability.** Everything is immutable unless you say `mut`.

```cs
string title = "Vard";
mut int count = 0;
```

**File-level access.** `only[...]` allows just the listed files;
`except[...]` allows all but them. Empty `[]` means private / public.

```cs
only[Parser] Token Peek() { }
except[] void Main() { }
```

**Plain-English logic.** `=` assigns; equality and logic use words.

```cs
if status is "Dead" or "Stunned" { }
```

Everything else planned for v1 is in [`SPEC.md`](docs/SPEC.md) and the
[Roadmap](#roadmap).

---

## Syntax Preview

Running `vard run examples/hello.vrd`:
```text
mut int[0..100] hp = 100;
mut string name = "Hello World!";
// COMMENT
hp = 50;

print(hp);
print(name);
```

Vard turns it into C behind the scenes:
```c
#include <stdio.h>

int main(void) {
    int hp = 100;
    const char* name = "Hello World!";
    hp = 50;
    printf("%d\n", hp);
    printf("%s\n", name);
    return 0;
}
```

Then compiles it with `gcc` and runs it:
```text
50
Hello World!
```

### Bigger example: a boss fight

[`examples/combat.vrd`](examples/combat.vrd) uses everything Vard has so far.
Its C translation is [`examples/combat.c`](examples/combat.c).

<details>
<summary><b>combat.vrd</b> (Vard)</summary>

```cs
// === Vard RPG: Boss Fight ===
// Shows off: immutable vs mut, ranged ints, strings,
// assignment, copying one variable into another, and print.

// --- Constants (no mut: these never change) ---
string hero = "Kael";
string boss = "The Hollow Warden";
int[0..100] max_hp = 100;
int[0..3] max_flasks = 3;

// --- Mutable state, every value has a range ---
mut int[0..100] hp = max_hp;
mut int[0..100] boss_hp = max_hp;
mut int[0..3] flasks = max_flasks;
mut string action = "Draws sword";

print("
+--------------+
|  BOSS FIGHT  |
+--------------+");
print(hero);
print("vs");
print(boss);

// --- Turn 1: hero opens strong ---
action = "Rising slash";
boss_hp = 70;

print("[Turn 1]");
print(action);
print(boss_hp);

// --- Turn 2: boss hits back hard ---
action = "Warden slams the ground";
hp = 25;

print("[Turn 2]");
print(action);
print(hp);

// --- Turn 3: drink a flask, back to full ---
action = "Drinks a flask";
flasks = 2;
hp = max_hp;

print("[Turn 3]");
print(action);
print(hp);
print(flasks);

// --- Turn 4: finisher ---
action = "Final strike";
boss_hp = 0;

print("[Turn 4]");
print(action);
print(boss_hp);

print("=== VICTORY ===");
print(hero);
print("stands alone.");
```

</details>

<details>
<summary><b>combat.c</b> (what Vard generates)</summary>

```c
#include <stdio.h>

int main(void) {
    const char* hero = "Kael";
    const char* boss = "The Hollow Warden";
    int max_hp = 100;
    int max_flasks = 3;
    int hp = max_hp;
    int boss_hp = max_hp;
    int flasks = max_flasks;
    const char* action = "Draws sword";
    printf("%s\n", "\n+--------------+\n|  BOSS FIGHT  |\n+--------------+");
    printf("%s\n", hero);
    printf("%s\n", "vs");
    printf("%s\n", boss);
    action = "Rising slash";
    boss_hp = 70;
    printf("%s\n", "[Turn 1]");
    printf("%s\n", action);
    printf("%d\n", boss_hp);
    action = "Warden slams the ground";
    hp = 25;
    printf("%s\n", "[Turn 2]");
    printf("%s\n", action);
    printf("%d\n", hp);
    action = "Drinks a flask";
    flasks = 2;
    hp = max_hp;
    printf("%s\n", "[Turn 3]");
    printf("%s\n", action);
    printf("%d\n", hp);
    printf("%d\n", flasks);
    action = "Final strike";
    boss_hp = 0;
    printf("%s\n", "[Turn 4]");
    printf("%s\n", action);
    printf("%d\n", boss_hp);
    printf("%s\n", "=== VICTORY ===");
    printf("%s\n", hero);
    printf("%s\n", "stands alone.");
    return 0;
}
```

</details>

---

## Architecture

Vard is built as a clean, multi-stage pipeline with zero external
parser generators.

<p align="center"><img src="assets/pipeline.svg" alt="Pipeline: 1_Chopper → 2_Objects → 3_Rules → 4_CWriter" width="800" /></p>

| Stage | Module | Job |
| :--- | :--- | :--- |
| **1** | `1_Chopper` | Text → tokens |
| **2** | `2_Objects` | Tokens → AST |
| **3** | `3_Rules` | Types, `mut`, ranges |
| **4** | `4_CWriter` | AST → C |

What works today is tracked feature by feature in the [Roadmap](#roadmap).

- **Chopper** reads words, numbers, `..`, strings and symbols, and skips
  `//` comments. Every token keeps its line number.
- **Objects** understands declarations (`mut`, `int[0..100]`), assignments
  (`hp = 50;`), `print(...)` and expressions with precedence (`or` < `and` <
  `is` < `<` `>` < `+` `-` < `*` `/` < unary `-` / `not`).
- **Rules** checks known types (`int`, `string`, `bool`), `mut`,
  declared-before-use, duplicate names, operator types, and range bounds
  (literals, range-into-range copies and range math like `a + b`).
- **CWriter** turns `int` / `string` / `bool`, expressions, assignments and `print` into C.

Bad Vard code stops the pipeline with a `CompileError` that names the line:
```text
Error: Line 1: Unknown variable 'nope'
```

### Roadmap

- [x] Lexer: words, numbers, ranges, strings, symbols, comments
- [x] Parser: variable declarations, assignments, `print(...)` → AST
- [ ] Parser: functions, `only[...]` / `except[...]` visibility
- [x] Expressions: `bool`, math, `<` `>` `<=` `>=`, `is` / `is not`, `and` / `or` / `not`
- [ ] Chained `is` checks (`status is "Dead" or "Stunned"`)
- [ ] `if`, `while`, `switch`
- [ ] `for` loops over `[..]` and `[..<]`, typed loop variables
- [ ] Fixed-size arrays with compile-time index checks
- [ ] Growable lists (`List<T>`)
- [ ] `->` pipelines fused into one C loop (terminal stages first)
- [ ] Plain structs
- [ ] Dictionaries & HashSets
- [x] Rules: mutability, type checks, declared-before-use
- [x] Rules: range bounds for literals and variable copies (`int[0..100]`)
- [x] Rules: range math for `+` / `-` / `*`
- [ ] Rules: `freeze`, unit tags (`int<hp>`), ranges through `/`
- [ ] Negative range bounds (`int[-10..10]`)
- [ ] Enums, multi-return, string interpolation, `watch`, `test`
- [x] CWriter: emit C, compile with `gcc` (`vard run`)
- [ ] Self-hosting: rewrite the compiler in Vard

---

## Quick Start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/) and `gcc` on
your `PATH`.

```bash
git clone https://github.com/lyx0z/Vard.git
cd Vard
dotnet run --project src/Vard -- run examples/hello.vrd
dotnet test   # xUnit tests for 3_Rules
```

Usage: `vard run <file.vrd>`. It compiles the file to a temporary C
program, builds it with `gcc`, runs it, and returns the program's exit
code.

---

## Structure

```text
Vard/
├── src/Vard/
│   ├── 1_Chopper/       # Lexer (TextChopper, Token, TokenType)
│   ├── 2_Objects/       # Parser & AST nodes
│   ├── 3_Rules/         # Validator (RuleChecker, DeclaredVar)
│   ├── 4_CWriter/       # C code generator (CodeWriter)
│   ├── CompileError.cs  # Error type for bad Vard code
│   └── Program.cs       # CLI: `vard run`, calls gcc
├── Vard.Tests/          # xUnit tests (RulesTests)
├── examples/            # Sample .vrd programs (+ combat.c output)
├── docs/SPEC.md         # Language spec & roadmap
├── assets/              # Logo & README images
├── CLAUDE.md            # Code style & review guidelines
└── LICENSE              # BSD 3-Clause
```

---

## How I Use AI

I'm building Vard to learn C# and how compilers work. I use
[Claude](https://claude.ai) as a reviewer, a mentor, and for the parts that
are still above my level. Here's an honest split:

**I wrote:**

- The language design: syntax, `mut`, ranged types, `except` / `only`
  ([`SPEC.md`](docs/SPEC.md))
- `1_Chopper`: the lexer, almost all of it
- `2_Objects`: most of the parser and AST (declarations, ranges, `print`,
  `ParseProgram`)
- `3_Rules`: the validator (types, `mut`, ranges) and its xUnit tests
- The specs for the pieces Claude built

**Claude wrote:**

- `4_CWriter/CodeWriter.cs`: the whole C code generator, plus its tests
- In `3_Rules`: range math for `+` / `-` / `*` (`MathRange`) and the expression tests
- `Program.cs`: the `vard run` CLI and the `gcc` runner
- `CompileError.cs`, plus parser helpers (`Peek`, `ParseAssign`,
  `ParseStatement`, `ParseInt`) and `Eof` handling
- Most of this README, the SVG art and `lang_bar.py`
- Project structure and git cleanup

Roughly, the front end (lexer, parser, rules) is mostly mine. The back end
(C output and CLI) is mostly Claude's. Claude also reviews every PR (rules
in [`CLAUDE.md`](CLAUDE.md)) and explains anything it writes, so I can
learn from it.

---

## License

[BSD 3-Clause](LICENSE). Use it, change it, ship it; keep the copyright
notice and don't use my name to promote your fork.

---

<div align="center">

<sub>Built from scratch, one stage at a time. Full language cheat sheet in <a href="docs/SPEC.md"><code>SPEC.md</code></a>.</sub>

</div>
