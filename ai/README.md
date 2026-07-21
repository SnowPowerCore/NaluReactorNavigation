# AI Assistance — Nalu.Reactor.Navigation

This folder contains **everything an AI coding assistant needs to work effectively in this repository**.
It is organized into two tiers so that models only load what they need:

| Folder    | Purpose                                                                 | When it loads          |
|-----------|-------------------------------------------------------------------------|------------------------|
| `rules/`  | Always-on context: what the project is, conventions, build/test setup.  | Every session          |
| `skills/` | On-demand guides: scenario playbooks (adding pages, intents, tests...). | When a task matches it |

> The skills in `skills/` are **not** loaded automatically. Each one has a `When to use` header
> explaining when it applies. Read the header first; only read the body when the task fits.

## How this is wired up

Each tool reads from a different conventional location, so the repo ships **three entry points**
that all point back to this folder:

| Tool / Model family                | Entry point (repo root)                  | Always-on         | On-demand                                                    |
|------------------------------------|------------------------------------------|-------------------|--------------------------------------------------------------|
| **GitHub Copilot** (VS Code / VS)  | `.github/copilot-instructions.md`        | `ai/rules/`       | `.github/instructions/*.instructions.md` (file-pattern based) |
| **GLM (z.ai)** / generic agents    | `AGENTS.md`                              | `ai/rules/`       | `ai/skills/`                                                  |
| **Claude** (Claude Code / editors) | `CLAUDE.md`                              | `ai/rules/`       | `ai/skills/`                                                  |

All three entry-point files share the same condensed knowledge so a model works even when it
cannot follow links. They explicitly reference the detailed files under `ai/`.

### Granular Copilot instructions (`.github/instructions/`)

VS Code Copilot also supports `*.instructions.md` files with an `applyTo` glob in YAML frontmatter
that load **only when a matching file is open in the editor**. The repo ships:

| Instruction file                          | `applyTo` (glob)                                                                 |
|-------------------------------------------|----------------------------------------------------------------------------------|
| `csharp-conventions.instructions.md`      | `**/*.cs`                                                                        |
| `msbuild.instructions.md`                 | `**/*.csproj,**/*.props,**/*.targets,**/*.slnx,**/*.sln`                         |
| `tests.instructions.md`                   | `tests/**/*.cs,tests/**/*.csproj`                                                |
| `navigation-engine.instructions.md`       | `src/Internals/**,src/ShellInfo/**,src/NavigationInfo/**` + key engine files     |
| `sample-pages.instructions.md`            | `sample/MauiProgram.cs,sample/App.cs,sample/Features/**`                         |
| `lifecycle-intents.instructions.md`       | `src/Interfaces/**,src/Extensions/NaluNavigationServiceExtensions.cs,sample/Features/**` |

Each one is short (rules the model must follow while editing those files) and links to the matching
`ai/skills/*.md` for depth. Patterns may overlap on purpose — multiple files load at once for
heavily-cross-cutting edits.

## File map

```
ai/
├── README.md                      ← you are here
├── rules/
│   ├── project.md                 ← project overview, tech stack, repo layout
│   ├── conventions.md             ← C# / DI / naming conventions
│   └── build-and-test.md          ← how to build, run, and test
└── skills/
    ├── README.md                  ← skill index (one-line descriptions)
    ├── add-page.md                ← add a new MauiReactor page/component
    ├── add-navigation.md          ← wire up navigation between pages
    ├── implement-lifecycle.md     ← use IAppearingAware / ILeavingGuard / etc.
    ├── use-intents.md             ← navigation intents & AwaitableIntent<T>
    ├── write-tests.md             ← write xUnit v3 + NSubstitute + FluentAssertions tests
    ├── engine-internals.md        ← deep dive: NavigationService, ShellProxy, leak detector
    └── troubleshoot-navigation.md ← diagnose navigation/lifecycle/disposal bugs

# entry points (repo root, sibling of ai/)
.github/copilot-instructions.md     ← always-on (Copilot)
.github/instructions/*.instructions.md  ← applyTo-gated (Copilot)
AGENTS.md                           ← GLM / z.ai + AGENTS.md-spec agents
CLAUDE.md                           ← Claude (mirrors AGENTS.md)
```

## Maintenance rules

1. **Keep `rules/` short.** It loads every session — prefer bullet points over prose.
2. **Keep skills self-contained.** Each skill must be readable without the others.
3. **Keep entry points in sync.** `AGENTS.md` and `CLAUDE.md` intentionally mirror each other; when
   you change one, change the other. `.github/copilot-instructions.md` carries the same summary.
4. **Update references when you move files.** The entry points and `.github/instructions/*` files
   name the `ai/...` paths they link to.
5. **Verify against source.** If a code example here drifts from the real API, fix the doc —
   do not let stale examples mislead the model.
