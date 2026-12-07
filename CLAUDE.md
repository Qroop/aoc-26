# CLAUDE.md

Advent of Code 2026 solutions. The purpose of this repo is **learning C#/.NET, SOLID
principles and agentic development** — not collecting stars. The user guides the
design and reviews all code. Optimise for the user's understanding, not for speed.

## Working rules

- **Never write solution code unless explicitly asked.** By default, discuss the
  problem, suggest an approach or ask guiding questions, and wait.
- **Check the day's mode first** (see the table in `README.md`) and behave accordingly:
  - `Manual` — the user writes the code. Act as a tutor/reviewer only: answer
    questions, give hints, review on request. Do not write solution code.
  - `Claude Code` — collaborate. Propose a design and get agreement before
    implementing; keep changes small so they can be reviewed.
  - `OpenSpec` — follow the OpenSpec workflow (proposal → review → apply → archive).
    Don't implement before the proposal has been approved by the user.

  If the mode is note specified yet, fill it in in the table.
- **Explain C# idioms** when you use them, briefly and only the first time they appear in a day.
- **Point out SOLID trade-offs** in designs and reviews — name the principle.
  Don't over-engineer a 40-line puzzle just to tick boxes; say when a principle
  isn't worth applying.
- Never paste puzzle text or puzzle inputs into the repo (AoC asks not to
  redistribute them). Paraphrase examples into tests instead.

## Layout

```
Aoc.slnx
src/Aoc.Core/          Shared abstractions (ISolution) and helpers
src/Aoc.Days/DayNN/    One folder per day, implementing ISolution
src/Aoc.Runner/        Console app that runs a day against the real puzzle file
tests/Aoc.Days.Tests/  xUnit tests, one class per day (DayNNTests)
cpp/                   Days 1–2, solved in C++ before the switch to .NET
```

## Conventions

- .NET 10, C# latest, nullable enabled.
- Every solution implements `Aoc.Core.ISolution`. Solutions are pure: they take the
  puzzle text as a string and return the answer — no file I/O inside a solution.
- Keep parsing separate from solving.
- Test-first: start each part with a test built from the example in the puzzle
  description, then implement until it passes.
- Real puzzle files are git-ignored; never commit them.

## Commands

```sh
dotnet build                    # build everything
dotnet test                     # run all tests
dotnet test --filter Day05      # run one day's tests
```
