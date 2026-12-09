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

<table>
<tr>
<th width="33%">Ranged types</th>
<th width="33%">Explicit mutability</th>
<th width="33%">Whitelist / blacklist access</th>
</tr>
<tr>
<td>

Bounds live in the type itself. No manual clamping.

```cs
mut int[0..100] hp = 100;
```

</td>
<td>

Everything is immutable unless you say `mut`.

```cs
string title = "Vard";
mut int count = 0;
```

</td>
<td>

`except[...]` hides from all but the listed types; `only[...]` exposes to all but them.

```cs
except[Parser] Token Peek() { }
only[] void Main() { }
```

</td>
</tr>
</table>

---

## Syntax Preview

<table>
<tr><th>Vard <code>.vrd</code></th><th>C output <sub>(planned)</sub></th></tr>
<tr>
<td>

```cs
mut int[0..100] hp = 100;
string name = "Vard";

hp = 250; // compile error: out of range
```

</td>
<td>

```c
int hp = 100;          /* bounds: 0..100 */
const char* name = "Vard";

/* rejected by 3_Rules before codegen */
```

</td>
</tr>
</table>

Running `TextChopper` on current `Examples/hello.vrd`:

```text
Token { Type = Word,   Text = mut,    Line = 2 }
Token { Type = Word,   Text = int,    Line = 2 }
Token { Type = Symbol, Text = [,      Line = 2 }
Token { Type = Number, Text = 0,      Line = 2 }
Token { Type = Range,  Text = ..,     Line = 2 }
Token { Type = Number, Text = 100,    Line = 2 }
Token { Type = Symbol, Text = ],      Line = 2 }
Token { Type = Word,   Text = hp,     Line = 2 }
Token { Type = Symbol, Text = =,      Line = 2 }
Token { Type = Number, Text = 100,    Line = 2 }
Token { Type = Symbol, Text = ;,      Line = 2 }
```

---

## Architecture

Vard is built as a clean, multi-stage pipeline with zero external parser generators.

<p align="center"><img src="assets/pipeline.svg" alt="Pipeline: 1_Chopper → 2_Objects → 3_Rules → 4_CWriter" width="800" /></p>

| Stage | Module | Status | What it does |
| :--- | :--- | :---: | :--- |
| **1** | `1_Chopper` | Done | Scans source into typed tokens (`Word`, `Number`, `Range`, `String`, `Symbol`) with line tracking and `//` comment stripping. |
| **2** | `2_Objects` | In Progress | Turns flat token streams into structured syntax objects (AST). |
| **3** | `3_Rules` | Planned | Enforces types, mutability, and compile-time/runtime range bounds (`int[0..100]`). |
| **4** | `4_CWriter` | Planned | Emits C code from the validated AST. |

### Roadmap

- [x] Lexer: words, numbers, ranges, strings, symbols, comments
- [ ] Parser: variable declarations → AST
- [ ] Parser: functions, `except[...]` / `only[...]` visibility
- [ ] Rules: mutability + type checks
- [ ] Rules: range bounds (`int[0..100]`)
- [ ] CWriter: emit C, compile with `gcc` / `clang`
- [ ] Self-hosting: rewrite the compiler in Vard

---

## Quick Start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/).

```bash
git clone https://github.com/lyx0z/Vard.git
cd Vard
dotnet run
```

---

## Structure

```text
Vard/
├── 1_Chopper/    # Lexer (TextChopper, Token, TokenType)
├── 2_Objects/    # Parser & AST nodes
├── 3_Rules/      # Semantic checks (planned)
├── 4_CWriter/    # C code generator (planned)
├── assets/       # Logo & README graphics
├── Examples/     # Sample .vrd programs
├── Program.cs    # Entry point
└── CLAUDE.md     # Code style & review guidelines
```

---

<div align="center">

<sub>Built from scratch, one stage at a time. Full language cheat sheet in <a href="SPEC.md"><code>SPEC.md</code></a>.</sub>

</div>
