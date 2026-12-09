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
<tr><th>Vard <code>.vrd</code></th><th>C output</th></tr>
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
int hp = 100;
const char* name = "Vard";

/* range check: 3_Rules (planned) */
```

</td>
</tr>
</table>

Running `vard run Examples/hello.vrd`:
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

---

## Architecture

Vard is built as a clean, multi-stage pipeline with zero external parser generators.

<p align="center"><img src="assets/pipeline.svg" alt="Pipeline: 1_Chopper → 2_Objects → 3_Rules → 4_CWriter" width="800" /></p>

| Stage | Module | Status | What it does |
| :--- | :--- | :---: | :--- |
| **1** | `1_Chopper` | Done | Scans source into typed tokens (`Word`, `Number`, `Range`, `String`, `Symbol`, `Eof`) with line tracking and `//` comment stripping. |
| **2** | `2_Objects` | In Progress | Parses tokens into AST objects: variable declarations (with `mut` and ranges like `int[0..100]`), assignments (`hp = 50;`) and `print(...)`. |
| **3** | `3_Rules` | Planned | Enforces types, mutability, declared-before-use, and range bounds. |
| **4** | `4_CWriter` | Working | Turns the AST into C (`int`, `string` → `const char*`, assignments, `print` → `printf`). |

Bad Vard code stops the pipeline with a `CompileError` that names the line:
```text
Error: Line 1: Unknown variable 'nope'
```

### Roadmap

- [x] Lexer: words, numbers, ranges, strings, symbols, comments
- [x] Parser: variable declarations, assignments, `print(...)` → AST
- [ ] Parser: functions, `except[...]` / `only[...]` visibility
- [ ] Rules: mutability + type checks
- [ ] Rules: range bounds (`int[0..100]`)
- [x] CWriter: emit C, compile with `gcc` (`vard run`)
- [ ] Self-hosting: rewrite the compiler in Vard

---

## Quick Start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/) and `gcc` on your `PATH`.

```bash
git clone https://github.com/lyx0z/Vard.git
cd Vard
dotnet run --project src/Vard -- run Examples/hello.vrd
```

Usage: `vard run <file.vrd>`. It compiles the file to a temporary C program, builds it with `gcc`, runs it, and returns the program's exit code.

---

## Structure

```text
Vard/
├── src/Vard/
│   ├── 1_Chopper/       # Lexer (TextChopper, Token, TokenType)
│   ├── 2_Objects/       # Parser & AST nodes
│   ├── 3_Rules/         # Validator (not started)
│   ├── 4_CWriter/       # C code generator (CodeWriter)
│   ├── CompileError.cs  # Error type for bad Vard code
│   └── Program.cs       # CLI: `vard run`, calls gcc
├── Examples/            # Sample .vrd programs
├── docs/SPEC.md         # Language spec & roadmap
├── assets/              # Logo & README images
└── CLAUDE.md            # Code style & review guidelines
```

---

## How I Use AI

I'm building Vard to learn C# and how compilers work, so I write the compiler myself. I use [Claude](https://claude.ai) mainly as a code reviewer and mentor. It reviews my changes, explains concepts, and points out bugs (the review rules are in [`CLAUDE.md`](CLAUDE.md)).

Claude also wrote a few pieces from my specs: the `gcc` runner in `Program.cs`, the first version of `CodeWriter`, and some small parser helpers.

---

<div align="center">

<sub>Built from scratch, one stage at a time. Full language cheat sheet in <a href="docs/SPEC.md"><code>SPEC.md</code></a>.</sub>

</div>
