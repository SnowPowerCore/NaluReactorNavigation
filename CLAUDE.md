# CLAUDE.md — Nalu.Reactor.Navigation

> This file is the entry point for **Claude** (Claude Code, Claude in editors). The canonical,
> always-maintained summary lives in [`AGENTS.md`](AGENTS.md) (same content, different filename for
> the AGENTS.md spec). Both files intentionally stay in sync; if you edit one, edit the other.
> Structured knowledge lives under [`ai/`](ai/README.md).

## What this project is

`Nalu.Reactor.Navigation` (NuGet `NaluNavigation.Reactor`) is a **.NET MAUI** navigation library
that integrates **MauiReactor** (reactive UI framework) with MAUI **Shell** navigation. It provides:

- Fluent navigation API: `Navigation.Relative().Push<T>()`, `Navigation.Absolute().Root<T>()`.
- `INavigationService.GoToAsync(INavigationInfo)` — the single navigation entry point.
- `NavigationHost` MauiReactor component wrapping a MAUI `Shell`.
- Page lifecycle hooks: `IEnteringAware`, `IAppearingAware`, `IDisappearingAware`, `ILeavingAware`,
  `ILeavingGuard` (all return `ValueTask`).
- Navigation intents incl. `AwaitableIntent<T>` for result-returning navigations.
- Leak detector for undisposed pages/components.

Stack: .NET 9 MAUI (Android/iOS/MacCatalyst/Windows) · MauiReactor 3.0.x · C# `latest` ·
`Nullable` enabled · `ImplicitUsings` enabled · **`IsAotCompatible=true`** · Central Package
Management (`Directory.Packages.props`).

## Repo layout

```
src/     → the library. RootNamespace=Nalu.
           Namespaces: Nalu, Nalu.Interfaces, Nalu.NavigationInfo,
           Nalu.Extensions, Nalu.ShellInfo, Nalu.Internals.
sample/  → runnable MAUI app. Each MauiReactor page = 3 partial files:
             HomePage.cs (Render+behavior) · HomePage.state.cs (state) · HomePage.props.cs (intent)
tests/   → xUnit v3 + NSubstitute + FluentAssertions.
           Targets net9.0-windows10.0.19041.0, RuntimeIdentifier=win-x64.
           InternalsVisibleTo the test assembly + DynamicProxyGenAssembly2.
```

## Non-negotiable rules

- **Nullable + ImplicitUsings on.** Don't add `using System;`. Annotate cleanly; minimize `!`.
- **AOT required.** No reflection-based (de)serialization or dynamic codegen. Annotate reflective
  `Type` usages with `[DynamicallyAccessedMembers]` (pattern: `NavigationConfigurator.AddPage`).
  Every ILxxxx trim warning must be resolved.
- **XML-doc every public member** (`<summary>`, `<param>`, `<typeparam>`, `<returns>`, `<exception>`).
- **Navigation only via `INavigationService.GoToAsync`** — never raw `Shell.GoToAsync`.
- **Registration**: `AddComponent<T>()` for MauiReactor components, `AddPage<TModel,TPage>()` for
  classic MAUI pages. Declare ShellContent backing with `Navigation.PageTypeProperty`, never `new`.
- **DI lifetimes**: `INavigationService` & `INavigationConfiguration` = singleton; registered
  pages/components = scoped. Inject via constructor.
- **No new warnings.** `NU1507` is already suppressed repo-wide; don't reintroduce.
- Match existing style (block namespaces where used, established type aliases like
  `using Component = MauiReactor.Component;`).

## Build & test (must be green before finishing)

```powershell
dotnet build Nalu.Reactor.Navigation.slnx
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj
```

Run a single test:
```powershell
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj --filter "FullyQualifiedName~NavigationConfiguratorTests"
```

Apple-platform compile items are gated by the `ApplePlatform` MSBuild target in `src/*.csproj` —
don't relocate `Platforms/Apple/**` without updating it.

## On-demand skills (read when the task matches)

Skills live under [`ai/skills/`](ai/skills/) and have a `When to use` header. Pick by task:

| Task                                            | Skill                                                    |
|-------------------------------------------------|----------------------------------------------------------|
| Add a page/component                            | [`ai/skills/add-page.md`](ai/skills/add-page.md)         |
| Wire navigation (push/pop/absolute/tabs/flyout) | [`ai/skills/add-navigation.md`](ai/skills/add-navigation.md) |
| Implement lifecycle hooks / leaving guards      | [`ai/skills/implement-lifecycle.md`](ai/skills/implement-lifecycle.md) |
| Use intents / `AwaitableIntent<T>`              | [`ai/skills/use-intents.md`](ai/skills/use-intents.md)   |
| Write/update tests                              | [`ai/skills/write-tests.md`](ai/skills/write-tests.md)   |
| Modify the engine (NavigationService, proxies)  | [`ai/skills/engine-internals.md`](ai/skills/engine-internals.md) |
| Diagnose nav / lifecycle / leak bugs            | [`ai/skills/troubleshoot-navigation.md`](ai/skills/troubleshoot-navigation.md) |

## Always-on context (deeper rules)

- [`ai/rules/project.md`](ai/rules/project.md) — full project overview, namespace map, mental model.
- [`ai/rules/conventions.md`](ai/rules/conventions.md) — complete coding conventions.
- [`ai/rules/build-and-test.md`](ai/rules/build-and-test.md) — commands, workflows, pitfalls.

## Workflow for any change

1. Read `ai/rules/project.md` + `ai/rules/conventions.md`.
2. Read the skill(s) matching the task.
3. Make the change following the rules above.
4. `dotnet build Nalu.Reactor.Navigation.slnx` → zero new warnings.
5. `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj` → green.
6. If you changed a public API, update XML docs and the relevant skill file under `ai/skills/`.
