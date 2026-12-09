#!/usr/bin/env python3
"""Generate a GitHub Linguist-style language bar (assets/lang-bar.svg).

Counts bytes per language across the repo, then renders a rounded pill bar
with a wrapping legend. Uses only the standard library.
"""

from __future__ import annotations

import os
import subprocess
from html import escape
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OUTPUT = ROOT / "assets" / "lang-bar.svg"

IGNORED_DIRS = {
    ".git", ".github", "bin", "obj", "assets",
    ".vs", ".vscode", ".idea", "node_modules", "packages", "TestResults",
}

# Non-code / config files. Anything not in LANGUAGES is skipped anyway,
# this list just makes the intent explicit.
IGNORED_EXTS = {
    ".md", ".json", ".yml", ".yaml", ".txt", ".csproj", ".sln", ".slnx",
    ".xml", ".toml", ".ini", ".cfg", ".lock", ".props", ".targets",
    ".png", ".jpg", ".jpeg", ".gif", ".svg", ".ico",
}

# extension -> (Linguist name, Linguist color)
LANGUAGES: dict[str, tuple[str, str]] = {
    # Custom
    ".vrd": ("Vard", "#F24E1E"),
    # .NET
    ".cs": ("C#", "#178600"),
    ".csx": ("C#", "#178600"),
    ".fs": ("F#", "#b845fc"),
    ".fsx": ("F#", "#b845fc"),
    ".vb": ("Visual Basic .NET", "#945db7"),
    # C family
    ".c": ("C", "#555555"),
    ".h": ("C", "#555555"),
    ".cpp": ("C++", "#f34b7d"),
    ".cc": ("C++", "#f34b7d"),
    ".cxx": ("C++", "#f34b7d"),
    ".hpp": ("C++", "#f34b7d"),
    ".hh": ("C++", "#f34b7d"),
    ".hxx": ("C++", "#f34b7d"),
    ".m": ("Objective-C", "#438eff"),
    ".mm": ("Objective-C++", "#6866fb"),
    # Systems
    ".rs": ("Rust", "#dea584"),
    ".go": ("Go", "#00ADD8"),
    ".zig": ("Zig", "#ec915c"),
    ".nim": ("Nim", "#ffc200"),
    ".d": ("D", "#ba595e"),
    ".asm": ("Assembly", "#6E4C13"),
    ".s": ("Assembly", "#6E4C13"),
    ".nasm": ("Assembly", "#6E4C13"),
    ".ll": ("LLVM", "#185619"),
    ".wat": ("WebAssembly", "#04133b"),
    # JVM
    ".java": ("Java", "#b07219"),
    ".kt": ("Kotlin", "#A97BFF"),
    ".kts": ("Kotlin", "#A97BFF"),
    ".scala": ("Scala", "#c22d40"),
    ".groovy": ("Groovy", "#4298b8"),
    ".clj": ("Clojure", "#db5855"),
    # Scripting
    ".py": ("Python", "#3572A5"),
    ".rb": ("Ruby", "#701516"),
    ".php": ("PHP", "#4F5D95"),
    ".pl": ("Perl", "#0298c3"),
    ".lua": ("Lua", "#000080"),
    ".r": ("R", "#198CE7"),
    ".jl": ("Julia", "#a270ba"),
    ".dart": ("Dart", "#00B4AB"),
    ".swift": ("Swift", "#F05138"),
    ".ex": ("Elixir", "#6e4a7e"),
    ".exs": ("Elixir", "#6e4a7e"),
    ".erl": ("Erlang", "#B83998"),
    ".hs": ("Haskell", "#5e5086"),
    ".ml": ("OCaml", "#ef7a08"),
    ".elm": ("Elm", "#60B5CC"),
    # Shell
    ".sh": ("Shell", "#89e051"),
    ".bash": ("Shell", "#89e051"),
    ".zsh": ("Shell", "#89e051"),
    ".fish": ("fish", "#4aae47"),
    ".ps1": ("PowerShell", "#012456"),
    ".psm1": ("PowerShell", "#012456"),
    ".bat": ("Batchfile", "#C1F12E"),
    ".cmd": ("Batchfile", "#C1F12E"),
    # Web
    ".js": ("JavaScript", "#f1e05a"),
    ".mjs": ("JavaScript", "#f1e05a"),
    ".cjs": ("JavaScript", "#f1e05a"),
    ".jsx": ("JavaScript", "#f1e05a"),
    ".ts": ("TypeScript", "#3178c6"),
    ".tsx": ("TypeScript", "#3178c6"),
    ".html": ("HTML", "#e34c26"),
    ".htm": ("HTML", "#e34c26"),
    ".css": ("CSS", "#663399"),
    ".scss": ("SCSS", "#c6538c"),
    ".vue": ("Vue", "#41b883"),
    ".svelte": ("Svelte", "#ff3e00"),
    ".razor": ("HTML+Razor", "#512be4"),
    ".cshtml": ("HTML+Razor", "#512be4"),
    # Misc
    ".sql": ("SQL", "#e38c00"),
    ".glsl": ("GLSL", "#5686a5"),
    ".hlsl": ("HLSL", "#aace60"),
    ".cmake": ("CMake", "#DA3434"),
    ".mk": ("Makefile", "#427819"),
    ".y": ("Yacc", "#4B6C4B"),
    ".g4": ("ANTLR", "#9DC3FF"),
}

# Files identified by exact name rather than extension.
FILENAMES: dict[str, tuple[str, str]] = {
    "Makefile": ("Makefile", "#427819"),
    "CMakeLists.txt": ("CMake", "#DA3434"),
    "Dockerfile": ("Dockerfile", "#384d54"),
}

FALLBACK_COLOR = "#cccccc"


def list_files() -> list[Path]:
    """Tracked files via git (respects .gitignore); falls back to a dir walk."""
    try:
        out = subprocess.run(
            ["git", "ls-files", "-z"], cwd=ROOT, check=True,
            capture_output=True,
        ).stdout.decode()
        return [ROOT / p for p in out.split("\0") if p]
    except (OSError, subprocess.CalledProcessError):
        files = []
        for dirpath, dirnames, filenames in os.walk(ROOT):
            dirnames[:] = [d for d in dirnames if d not in IGNORED_DIRS]
            files.extend(Path(dirpath) / f for f in filenames)
        return files


def detect(path: Path) -> tuple[str, str] | None:
    rel = path.relative_to(ROOT)
    if any(part in IGNORED_DIRS for part in rel.parts[:-1]):
        return None
    if path.name in FILENAMES:
        return FILENAMES[path.name]
    ext = path.suffix.lower()
    if ext in IGNORED_EXTS:
        return None
    return LANGUAGES.get(ext)


def collect() -> list[tuple[str, str, int]]:
    totals: dict[str, list] = {}
    for path in list_files():
        lang = detect(path)
        if lang is None or not path.is_file():
            continue
        name, color = lang
        entry = totals.setdefault(name, [color, 0])
        entry[1] += path.stat().st_size
    rows = [(name, color, size) for name, (color, size) in totals.items() if size > 0]
    rows.sort(key=lambda r: (-r[2], r[0]))
    return rows


def text_width(s: str, font_size: float = 12) -> float:
    # Rough average glyph width for a sans-serif UI font.
    return len(s) * font_size * 0.6


def render(rows: list[tuple[str, str, int]]) -> str:
    width = 800
    bar_y, bar_h = 0, 8
    legend_top = bar_h + 16
    line_h = 22
    dot_r = 4
    gap = 20

    total = sum(size for _, _, size in rows)
    parts: list[str] = []

    # Bar segments, clipped to a rounded pill.
    x = 0.0
    if total == 0:
        parts.append(f'<rect width="{width}" height="{bar_h}" fill="{FALLBACK_COLOR}"/>')
    for i, (name, color, size) in enumerate(rows):
        w = width - x if i == len(rows) - 1 else width * size / total
        parts.append(
            f'<rect x="{x:.2f}" y="{bar_y}" width="{w:.2f}" height="{bar_h}" fill="{color}">'
            f"<title>{escape(name)} {size / total * 100:.1f}%</title></rect>"
        )
        x += w

    # Legend with wrapping.
    legend: list[str] = []
    lx, ly = 0.0, legend_top + line_h / 2
    for name, color, size in rows:
        pct = f"{size / total * 100:.1f}%"
        item_w = dot_r * 2 + 6 + text_width(name) + 4 + text_width(pct) + gap
        if lx > 0 and lx + item_w > width:
            lx, ly = 0.0, ly + line_h
        tx = lx + dot_r * 2 + 6
        legend.append(
            f'<circle cx="{lx + dot_r:.1f}" cy="{ly:.1f}" r="{dot_r}" fill="{color}"/>'
            f'<text x="{tx:.1f}" y="{ly:.1f}" class="name">{escape(name)}</text>'
            f'<text x="{tx + text_width(name) + 4:.1f}" y="{ly:.1f}" class="pct">{pct}</text>'
        )
        lx += item_w

    height = int(ly + line_h / 2) if rows else bar_h
    return f"""<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 {width} {height}" role="img" aria-label="Languages">
  <style>
    text {{ font: 12px -apple-system, BlinkMacSystemFont, "Segoe UI", "Noto Sans", Helvetica, Arial, sans-serif; dominant-baseline: central; }}
    .name {{ fill: #1f2328; font-weight: 600; }}
    .pct {{ fill: #59636e; }}
    @media (prefers-color-scheme: dark) {{
      .name {{ fill: #f0f6fc; }}
      .pct {{ fill: #9198a1; }}
    }}
  </style>
  <clipPath id="pill"><rect width="{width}" height="{bar_h}" rx="{bar_h / 2}"/></clipPath>
  <g clip-path="url(#pill)">
    {"".join(parts)}
  </g>
  <g>
    {"".join(legend)}
  </g>
</svg>
"""


def main() -> None:
    rows = collect()
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(render(rows), encoding="utf-8")
    total = sum(r[2] for r in rows) or 1
    for name, _, size in rows:
        print(f"{name:<20} {size:>8} B  {size / total * 100:5.1f}%")
    print(f"Wrote {OUTPUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
