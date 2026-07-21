# Coding Conventions — Nalu.Reactor.Navigation

These conventions apply on top of standard C# / .NET MAUI guidance. Follow them for all changes.

## General C#

- `Nullable` is **enabled everywhere**. Never disable it. Annotate APIs cleanly; no `!` sprinkles.
- `ImplicitUsings` is on — do **not** add `using System;` / `using System.Collections.Generic;` etc.
- `LangVersion` is `latest`. Prefer modern C#: `file`-scoped namespaces would be ideal but the repo
  currently uses **block namespaces** for many files — match the surrounding file.
- **AOT compatibility is required** (`IsAotCompatible=true`). Rules:
  - Do **not** use reflection to deserialize or construct types at runtime.
  - Use `[DynamicallyAccessedMembers]` on `Type` parameters/properties when you reflect over them.
    See `NavigationConfigurator.AddPage<...>()` for the established pattern.
  - Avoid `System.Reflection.Emit` and dynamic code generation.
- XML docs are written for **all public** members (interfaces, classes, properties, methods).
  Use `<summary>`, `<param name="...">`, `<typeparam name="...">`, `<returns>`, `<exception cref="...">`.

## Namespaces & file organization

- Root namespace is **`Nalu`** (the shipping library) — even though files live under `src/`.
- Public interfaces → `Nalu.Interfaces`.
- DI/MauiAppBuilder extensions live in `Nalu.Extensions` with `// ReSharper disable once CheckNamespace`.
- Navigation request model → `Nalu.NavigationInfo`.
- Shell wrappers → `Nalu.ShellInfo`.
- Engine internals → `Nalu.Internals` (not part of the public API; test-only visibility via `InternalsVisibleTo`).
- Put extension methods in a `static class XxxExtensions`, one concern per file.

## MAUI / MauiReactor specifics

- This library targets **MauiReactor components** primarily, but also supports classic MAUI
  `ContentPage` subclasses via `AddPage<TPageModel, TPage>()`.
- Type aliases are used to disambiguate MAUI vs MauiReactor types, e.g.:
  ```csharp
  using Component = MauiReactor.Component;
  using Page = Microsoft.Maui.Controls.Page;
  using Shell = Microsoft.Maui.Controls.Shell;
  ```
  Reuse these exact aliases when both frameworks appear in the same file.
- A MauiReactor page in the sample is split into **three partial files**:
  - `HomePage.cs`        — `Render()` and behavior
  - `HomePage.state.cs`  — the `HomePageState` class
  - `HomePage.props.cs`  — the `HomePageProps` class (the navigation intent)
  Keep this split when adding pages to the sample.
- ShellContents declare their backing component via the attached property:
  ```csharp
  ShellContent("Home").Set(NavigationInfo.Navigation.PageTypeProperty, typeof(HomePage))
  ```
  Never call `new HomePage()` directly inside XAML/ShellContent for routed pages.

## DI / registration

- `NavigationConfigurator` both registers services and records the page→component map.
- Page models and pages/components registered through the configurator are **scoped** (one instance
  per navigation scope), so inject dependencies via constructor — never via service-locator.
- `INavigationService` and `INavigationConfiguration` are **singletons**.
- `INavigationServiceProvider` is **scoped** (resolves the active page/props for the current navigation).

## Fluent builders

- Builders return **interfaces**, not concrete types, to control what's callable at each step.
  Example: `RelativeNavigation` exposes `IRelativeNavigationInitialBuilder` so `Push`/`Pop` are the
  only visible entry points.
- Keep `With*` methods on configurators/builders returning `this` (the same builder type) for chaining.

## Null-argument & state validation

- `ArgumentNullException.ThrowIfNull(x)` at the top of public methods.
- Throw `InvalidOperationException` (or the library's `InvalidNavigationException`) with a clear
  message for invalid navigation state.

## Stylistic flags

- The codebase uses `#pragma warning disable IDE0290` in places where primary constructors are
  intentionally avoided. Match local style; do not mass-rewrite.
- `SA1402` / `SA1649` are disabled in `NavigationInfo/` files that hold multiple types per file.

## Git & commits (inferred)

- Keep changes minimal and focused; this is a small, public library — every public API change is
  potentially breaking.
- Run **all tests** before considering work done (see `build-and-test.md`).
