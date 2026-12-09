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

Running `TextChopper` on current `Examples/hello.vrd`:
```text
mut int[0..100] hp = 100;
mut string name = "Hello World!";
// COMMENT
```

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

```text
.vrd source ──▶ [ 1_Chopper ] ──▶ [ 2_Objects ] ──▶ [ Validator ] ──▶ [ Backend ]
                   (Lexer)           (Parser)        (Semantics)       (Codegen)
```

| Stage | Module | Status | What it does |
| :--- | :--- | :---: | :--- |
| **1** | `1_Chopper` | Done | Scans source into typed tokens (`Word`, `Number`, `Range`, `String`, `Symbol`) with line tracking and `//` comment stripping. |
| **2** | `2_Objects` | In Progress | Turns flat token streams into structured syntax objects (AST). |
| **3** | `Validator` | Planned | Enforces types, mutability, and compile-time/runtime range bounds (`int[0..100]`). |
| **4** | `Backend` | Planned | Executes or compiles Vard programs. |

---

## Quick Start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/).

```bash
git clone https://github.com/lyx0z/Vard.git
cd Vard
dotnet run --project src/Vard
```

---

## Structure

```text
Vard/
├── src/Vard/
│   ├── 1_Chopper/       # Lexer (TextChopper, Token, TokenType)
│   ├── 2_Objects/       # Parser & AST nodes
│   ├── 3_Rules/         # Validator (not started)
│   ├── 4_CWriter/       # Backend (not started)
│   ├── CompileError.cs  # Error type for bad Vard code
│   └── Program.cs       # Entry point
├── Examples/            # Sample .vrd programs
├── docs/SPEC.md         # Language spec & roadmap
├── assets/              # Logo & README images
└── CLAUDE.md            # Code style & review guidelines
```
