<div align="center">

<img src="assets/logo.png" alt="Vard Logo" width="160" />

# Vard

**A custom programming language & compiler written from scratch in C# (.NET 10).**  
*Explicit mutability. Built-in ranged types. Zero boilerplate.*

![.NET 10](https://img.shields.io/badge/.NET-10-000000?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Compiler-000000?style=for-the-badge&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-In_Progress-000000?style=for-the-badge)

<img src="assets/lang-bar.svg" alt="Languages" />

</div>


---

## Syntax Preview

```text
// Explicit mutability & native ranged types
mut int[0..100] hp = 100;
mut string name = "Nikita";
```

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

```text
.vrd source ──▶ [ 1_Chopper ] ──▶ [ 2_Objects ] ──▶ [ 3_Rules ] ──▶ [ 4_CWriter ] ──▶ gcc ──▶ run
                   (Lexer)           (Parser)       (Semantics)      (C codegen)
```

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
