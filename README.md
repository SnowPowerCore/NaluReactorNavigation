# Nalu.Reactor.Navigation

[![NuGet](https://img.shields.io/nuget/v/NaluNavigation.Reactor.svg)](https://www.nuget.org/packages/NaluNavigation.Reactor)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE.md)

> A **.NET MAUI** navigation library that integrates **[MauiReactor]** with MAUI **Shell** —
> providing a fluent navigation API, an `INavigationService`, page lifecycle hooks, navigation
> intents (including result-returning ones), and a leak detector.

[MauiReactor]: https://github.com/adospace/reactorui-maui

---

## ✨ Features

- 🚀 **Fluent navigation API** — `Navigation.Relative().Push<T>()`, `Navigation.Absolute().Root<T>()`.
- 🧠 **Single entry point** — `INavigationService.GoToAsync(INavigationInfo)`.
- 🧩 **`NavigationHost`** — a MauiReactor component that wraps a MAUI `Shell` and takes over navigation.
- 🔄 **Page lifecycle hooks** — `IEnteringAware`, `IAppearingAware`, `IDisappearingAware`,
  `ILeavingAware`, `ILeavingGuard` (all `ValueTask`).
- 📨 **Navigation intents** — strongly-typed payloads delivered to the target page.
- 🔁 **Result-returning navigations** — `AwaitableIntent<T>` + `ResolveIntentAsync<TPage,TResult>`
  for picker/editor flows (await a pushed page like a dialog).
- 🔍 **Leak detector** — surfaces pages/components that fail to dispose.
- 🦺 **AOT-ready** — `IsAotCompatible=true`, no reflection-driven deserialization.

## 📦 Install

```powershell
dotnet add package NaluNavigation.Reactor
```

Then wire it up in `MauiProgram.cs`:

```csharp
using MauiReactor;
using Nalu.Extensions;

var builder = MauiApp.CreateBuilder();

builder
    .UseMauiReactorApp<App>()
    .UseNaluNavigation(config => config
        .AddComponent<HomePage>()
        .AddComponent<SecondPage>());

return builder.Build();
```

And wrap your `Shell` in `NavigationHost` (in your root `App` component):

```csharp
using MauiReactor;
using Nalu.NavigationInfo;

public partial class App : Component
{
    public override VisualNode Render() =>
        new NavigationHost(() =>
            Shell(
                FlyoutItem("Home",
                    ShellContent("Home")
                        .Set(Navigation.PageTypeProperty, typeof(HomePage))
                )
            )
        );
}
```

## 🚀 Quick start

Navigate to another page, passing a strongly-typed payload:

```csharp
[Inject] private readonly INavigationService _navigation;

private Task OpenDetailAsync(int id) =>
    _navigation.GoToAsync(
        Navigation.Relative()
                  .Push<DetailPage>()
                  .WithIntent(new DetailPageProps { Id = id }));
```

Receive it on the target page through a lifecycle hook:

```csharp
public partial class DetailPage : Component<DetailPageState, DetailPageProps>, IAppearingAware<DetailPageProps>
{
    public ValueTask OnAppearingAsync(DetailPageProps intent)
    {
        State.Id = intent?.Id ?? 0;
        return ValueTask.CompletedTask;
    }
}
```

Return a result from a pushed page with `AwaitableIntent<T>`:

```csharp
Contact chosen = await _navigation.ResolveIntentAsync<ContactPickerPage, Contact>(
    new ContactPickerIntent { PreselectedId = currentId });
```

## 🎯 Supported platforms

| Platform         | Target                                |
|------------------|---------------------------------------|
| Android          | `net9.0-android` (min API 21)         |
| iOS              | `net9.0-ios` (min 12.2)               |
| Mac Catalyst     | `net9.0-maccatalyst` (min 15.0)       |
| Windows          | `net9.0-windows10.0.19041.0`          |

## 📚 Documentation

Full developer documentation lives in [`docs/`](docs/) and is structured for
[GitHub Wiki](https://docs.github.com/en/communities/documenting-your-project-with-wikis) publishing.

| Topic                  | Document                                                  |
|------------------------|-----------------------------------------------------------|
| Home / overview        | [`docs/Home.md`](docs/Home.md)                            |
| Installation           | [`docs/Installation.md`](docs/Installation.md)            |
| Getting started        | [`docs/Getting-Started.md`](docs/Getting-Started.md)      |
| Configuration          | [`docs/Configuration.md`](docs/Configuration.md)           |
| Page registration      | [`docs/Page-Registration.md`](docs/Page-Registration.md)   |
| Navigation             | [`docs/Navigation.md`](docs/Navigation.md)                |
| Tabs & flyout          | [`docs/Tabs-and-Flyout.md`](docs/Tabs-and-Flyout.md)       |
| Lifecycle hooks        | [`docs/Lifecycle-Hooks.md`](docs/Lifecycle-Hooks.md)       |
| Navigation intents     | [`docs/Navigation-Intents.md`](docs/Navigation-Intents.md) |
| Best practices         | [`docs/Best-Practices.md`](docs/Best-Practices.md)         |
| Troubleshooting        | [`docs/Troubleshooting.md`](docs/Troubleshooting.md)       |
| Sample app             | [`docs/Sample-App.md`](docs/Sample-App.md)                 |

AI-assisted development knowledge (skills & rules) lives under [`ai/`](ai/README.md).

## 🗂 Repository layout

```
Nalu.Reactor.Navigation.slnx
├── src/        → the shipping library (NuGet: NaluNavigation.Reactor)
├── sample/     → runnable MAUI app exercising the library
├── tests/      → xUnit v3 + NSubstitute + FluentAssertions
├── docs/       → developer documentation (GitHub Wiki-compatible)
└── ai/         → AI agent skills & rules (for Copilot/Claude/z.ai)
```

## 🛠 Build & test

Requirements: **.NET 9 SDK** with the **MAUI workload** (`dotnet workload install maui`).

```powershell
dotnet build Nalu.Reactor.Navigation.slnx
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj
```

Run a single test class:

```powershell
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj --filter "FullyQualifiedName~NavigationConfiguratorTests"
```

## 🤝 Contributing

Contributions are welcome! Please:

1. Read [`AGENTS.md`](AGENTS.md) / [`CLAUDE.md`](CLAUDE.md) / [`.github/copilot-instructions.md`](.github/copilot-instructions.md)
   for project conventions (these three files are kept in sync).
2. Keep the build **green with zero new warnings**.
3. Keep all tests passing.
4. Update XML docs for any public API you touch, and update the relevant entry under
   [`docs/`](docs/) and [`ai/skills/`](ai/skills/).

## 📄 License

Released under the **MIT License** — see [`LICENSE.md`](LICENSE.md).

Third-party notices (MauiReactor, MAUI, xUnit, NSubstitute, FluentAssertions, …) are in
[`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).
