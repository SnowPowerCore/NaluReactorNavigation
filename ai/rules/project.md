# Project Overview — Nalu.Reactor.Navigation

## What this is

`Nalu.Reactor.Navigation` (NuGet `NaluNavigation.Reactor`) is a **.NET MAUI navigation library**
that integrates the **MauiReactor** reactive UI framework with MAUI **Shell** navigation.

It provides:

- A **fluent API** to map pages/components and declare navigation requests.
- A `NavigationHost` MauiReactor component that wraps a MAUI `Shell` and takes over navigation.
- An `INavigationService` abstraction that replaces raw `Shell.GoToAsync` calls.
- **Relative / absolute** navigation builders: `Navigation.Relative().Push<T>()`, `Navigation.Absolute().Root<T>()`.
- **Navigation intents** — arbitrary objects passed to the target page, including
  `AwaitableIntent<T>` for result-returning navigations (like `await`-able dialogs).
- **Page lifecycle hooks**: `IEnteringAware`, `IAppearingAware`, `IDisappearingAware`,
  `ILeavingAware`, `ILeavingGuard`.
- **Leak detection** for pages/components that fail to dispose.

## Tech stack

| Component              | Version / value                                  |
|------------------------|--------------------------------------------------|
| Target                 | .NET 9 MAUI multi-target (`net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst`, `net9.0-windows10.0.19041.0`) |
| Microsoft.Maui.Controls | 9.0.x                                            |
| Reactor.Maui           | 3.0.x                                            |
| C# `LangVersion`       | `latest`                                         |
| `Nullable`             | enabled                                          |
| `ImplicitUsings`       | enabled                                          |
| `IsAotCompatible`      | `true` — **avoid reflection-heavy patterns**     |
| Central Package Mgmt   | yes (`Directory.Packages.props`)                 |
| Test framework         | xUnit v3 (`xunit.v3`), NSubstitute, FluentAssertions |

## Solution layout

```
Nalu.Reactor.Navigation.slnx
├── src/        → the shipping library (Nalu.Reactor.Navigation.csproj, RootNamespace=Nalu)
├── sample/     → runnable MAUI app exercising the library (Nalu.Reactor.Navigation.Sample)
└── tests/      → xUnit v3 tests (Nalu.Reactor.Navigation.Tests, net9.0-windows10.0.19041.0)
```

## Key namespaces (in `src/`)

| Namespace           | Contains                                                                                 |
|---------------------|------------------------------------------------------------------------------------------|
| `Nalu`              | Top-level public types: `NavigationConfigurator`, `NavigationBehavior`, `NavigationHost`, `INavigationConfiguration` impl |
| `Nalu.Interfaces`   | Public interfaces: `INavigationService`, lifecycle hooks, `AwaitableIntent`, enums       |
| `Nalu.NavigationInfo` | Navigation request model: `Navigation`, `RelativeNavigation`, `AbsoluteNavigation`, `INavigationSegment`, `NavigationSegmentAttribute` |
| `Nalu.Extensions`   | `MauiAppBuilder` / service-collection extension methods (`UseNaluNavigation`, `ResolveIntentAsync`) |
| `Nalu.ShellInfo`    | Shell proxy abstractions (`IShellProxy`, `IShellItemProxy`, …) over MAUI Shell          |
| `Nalu.Internals`    | Engine internals (`NavigationService`, `LeakDetector`, `PageNavigationContext`, `ShellProxy`) |

## Core abstractions (mental model)

```
MauiAppBuilder
   └─ .UseNaluNavigation(config => config.AddComponent<HomePage>()...)   ← registration & mapping
        │
        ├─ INavigationConfiguration   (singleton)  ← page→component map, behavior, leak state
        ├─ INavigationService         (singleton)  ← the engine: GoToAsync(INavigationInfo)
        └─ INavigationServiceProvider (scoped)     ← resolves the active page/component & props

NavigationHost (MauiReactor Component)
   └─ wraps Shell(...) and attaches the engine on mount
        └─ ShellContent("Home").Set(Navigation.PageTypeProperty, typeof(HomePage))
```

A navigation request flows like this:

```
code:  Navigation.Relative().Push<SecondPage>().WithIntent(props)
   └──> INavigationService.GoToAsync(INavigationInfo)
        └──> resolves target via mapping → builds a Shell route → Shell.GoToAsync(route)
             └──> page/component is created from DI scope → intent delivered via lifecycle hook
```

## InternalsVisibleTo

The library exposes internals to:
- `Nalu.Reactor.Navigation.Tests`
- `DynamicProxyGenAssembly2` (NSubstitute proxy generation)

So tests can construct internal types and mock internal interfaces.
