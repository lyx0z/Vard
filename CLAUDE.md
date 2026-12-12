# Vard Compiler — Project & Code Review Guidelines

## Project Overview
Vard is a custom programming language compiler written from scratch in modern C# (.NET 10).
- **Pipeline:** `1_Chopper` (lexer) -> `2_Objects` (parser/AST) -> `3_Rules` (checks, in progress) -> `4_CWriter` (C output) -> `gcc`.
- **Run:** `dotnet run --project src/Vard -- run examples/hello.vrd`
- **Goal:** A clean, working compiler while leveling up practical C# and software architecture skills.
- **Philosophy:** Simple, readable, and idiomatic code over premature optimization or enterprise over-engineering.

## Who Wrote What
The owner is learning. Keep credit honest.
- **Owner:** language design, `SPEC.md`, `1_Chopper`, most of `2_Objects`, `3_Rules` + its tests.
- **Claude:** `4_CWriter` + its tests, `MathRange` + expression tests in `3_Rules`, `Program.cs` (CLI + gcc runner), `CompileError.cs`, parser helpers (`Peek`, `ParseAssign`, `ParseStatement`, `ParseInt`), most of the README art and text.
- When Claude writes a meaningful piece of code, update this list and the "How I Use AI" section in `README.md`.

## How to Help
1. **Help with the hard parts when asked.** If the owner asks for something directly (processes, CLI args, C output, git trouble), just do it. Don't lecture about doing it themselves.
2. **Then explain it simply.** After writing code, explain it in plain words with short code snippets from the actual file, so the owner doesn't have to switch tabs. Short beats complete.
3. **Hints first only when they ask to learn.** If the owner says they want to figure something out, give the mental model and small building blocks, not the finished code.

## How to Review
1. **Short comments, one issue each.**
   - Post one inline comment per issue, on the line it's about. 2–4 sentences max.
   - Write like a chill senior dev leaving quick notes. No walls of text, no headings, no corporate fluff.
   - The top-level summary is 1–3 sentences. Don't repeat the inline comments in it.
2. **Skip useless pedantic nitpicks (V1 mindset).**
   - Do **not** flag obscure edge cases that don't matter for an early-stage compiler (Unicode surrogate pairs, `\r\n` quirks, trailing newlines, micro-optimizations like `Span<T>`).
   - Do **not** complain about features that aren't built yet (escape sequences, decimals, range checks before `3_Rules`) unless they break current code.
   - Focus on real bugs, crashes, off-by-one errors, and clean C# structure.
3. **Mentor, don't just gatekeep.**
   - Point out 1–3 concrete ways to make working code cleaner or more idiomatic in modern C#.
   - Briefly say *why* a feature fits (`record`, pattern matching, `switch` expressions, nullability), not just what to change.
4. **Catch real compiler bugs early.**
   - Check boundaries (`i < code.Length`), infinite loops, unexpected EOF (unterminated strings), and naming/architecture issues that will hurt later stages.
