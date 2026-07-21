# Copilot instructions — Nalu.Reactor.Navigation

> Full, structured knowledge lives under [`ai/`](ai/README.md). This file is the always-loaded
> summary for GitHub Copilot. Read the linked files when a task needs depth.

## Project in one paragraph

`Nalu.Reactor.Navigation` (NuGet `NaluNavigation.Reactor`) is a **.NET MAUI** navigation library that
integrates **MauiReactor** (a reactive UI framework) with MAUI **Shell**. It adds: a fluent
navigation API (`Navigation.Relative()` / `Navigation.Absolute()`), an `INavigationService`,
page lifecycle hooks (`IAppearingAware`, `ILeavingGuard`, …), navigation intents
(incl. `AwaitableIntent<T>` for result-returning trips), and a leak detector. Targets .NET 9 MAUI
across Android/iOS/MacCatalyst/Windows, `IsAotCompatible=true`, CPM enabled, nullable enabled.

## Repo layout

```
src/     → the library   (RootNamespace=Nalu; namespaces: Nalu, Nalu.Interfaces, Nalu.NavigationInfo,
                          Nalu.Extensions, Nalu.ShellInfo, Nalu.Internals)
sample/  → runnable MAUI app (MauiReactor components, three partial files per page:
           HomePage.cs / HomePage.state.cs / HomePage.props.cs)
tests/   → xUnit v3 + NSubstitute + FluentAssertions (targets net9.0-windows10.0.19041.0, win-x64)
```

## Always follow

- **Nullable + ImplicitUsings on.** No `using System;`. Annotate cleanly; avoid `!`.
- **AOT required.** No reflection-driven deserialization. Annotate reflective `Type` usages with
  `[DynamicallyAccessedMembers]` (see `NavigationConfigurator.AddPage` for the pattern). Resolve all
  ILxxxx warnings.
- **XML-doc every public member.**
- **DI**: `INavigationService` + `INavigationConfiguration` = singleton; pages/components registered
  via the configurator = **scoped**. Inject, don't service-locate.
- **Navigation always through `INavigationService.GoToAsync`** — never raw `Shell.GoToAsync`.
- **Register pages** with `AddComponent<T>()` (MauiReactor) or `AddPage<TModel,TPage>()` (classic).
  Declare ShellContent backing via `Navigation.PageTypeProperty`, never `new`.
- Match existing style (block namespaces, `#pragma warning disable IDE0290` where present, type
  aliases `using Component = MauiReactor.Component;`, etc.).
- Introduce **no** new warnings.

## Build & test

```powershell
dotnet build Nalu.Reactor.Navigation.slnx
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj
```

Both must be green before declaring work done. (Apple-platform items are gated by the `ApplePlatform`
MSBuild target — don't move `Platforms/Apple/**`.)

## When a task matches, read the matching skill under `ai/skills/`

| If the task is about…                          | Read                                                                |
|------------------------------------------------|---------------------------------------------------------------------|
| Adding a page/component                        | [`ai/skills/add-page.md`](ai/skills/add-page.md)                    |
| Wiring navigation (push/pop/absolute/tabs)     | [`ai/skills/add-navigation.md`](ai/skills/add-navigation.md)        |
| Lifecycle hooks (`IAppearingAware`, guards…)   | [`ai/skills/implement-lifecycle.md`](ai/skills/implement-lifecycle.md) |
| Intents / `AwaitableIntent<T>`                 | [`ai/skills/use-intents.md`](ai/skills/use-intents.md)              |
| Writing tests                                  | [`ai/skills/write-tests.md`](ai/skills/write-tests.md)              |
| Modifying the engine (`NavigationService`…)    | [`ai/skills/engine-internals.md`](ai/skills/engine-internals.md)    |
| Debugging navigation/lifecycle/leaks           | [`ai/skills/troubleshoot-navigation.md`](ai/skills/troubleshoot-navigation.md) |

## Detailed references

- [`ai/rules/project.md`](ai/rules/project.md) — stack, namespaces, core abstractions, mental model.
- [`ai/rules/conventions.md`](ai/rules/conventions.md) — full coding conventions.
- [`ai/rules/build-and-test.md`](ai/rules/build-and-test.md) — commands & pitfalls.
