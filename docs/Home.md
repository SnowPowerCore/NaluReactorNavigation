# Nalu.Reactor.Navigation

> A **.NET MAUI** navigation library that integrates **[MauiReactor]** with MAUI **Shell** —
> providing a fluent navigation API, an `INavigationService`, page lifecycle hooks, navigation
> intents (including result-returning ones), and a leak detector.

[MauiReactor]: https://github.com/adospace/reactorui-maui

---

## Why use it?

| Stock MAUI Shell                                | With Nalu.Reactor.Navigation                                  |
|-------------------------------------------------|---------------------------------------------------------------|
| `Shell.Current.GoToAsync("Details?id=42")`      | `await _navigation.GoToAsync(Navigation.Relative().Push<DetailsPage>().WithIntent(...))` |
| Stringly-typed routes, manual query parsing     | Strongly-typed fluent builders + intent objects               |
| No standard lifecycle hooks for "leaving guard" | `IEnteringAware`, `IAppearingAware`, `IDisappearingAware`, `ILeavingAware`, `ILeavingGuard` |
| Push/pop return nothing                         | `AwaitableIntent<T>` for picker/editor flows (`await` a page) |
| Easy to leak pages                              | Built-in leak detector                                        |

## Features at a glance

- 🚀 **Fluent navigation API** — `Navigation.Relative().Push<T>()`, `Navigation.Absolute().Root<T>()`.
- 🧠 **Single entry point** — `INavigationService.GoToAsync(INavigationInfo)`.
- 🧩 **NavigationHost** MauiReactor component that wraps a MAUI `Shell`.
- 🔄 **Lifecycle hooks** — entering / appearing / disappearing / leaving / leaving-guard (all `ValueTask`).
- 📨 **Intents** — strongly-typed payloads delivered to the target page.
- 🔁 **Result-returning navigations** — `AwaitableIntent<T>` + `ResolveIntentAsync<TPage,TResult>`.
- 🔍 **Leak detector** — surfaces pages/components that fail to dispose.
- 🦺 **AOT-ready** — `IsAotCompatible=true`, no reflection-driven deserialization.

## Supported platforms

| Platform         | Target                                |
|------------------|---------------------------------------|
| Android          | `net9.0-android`                      |
| iOS              | `net9.0-ios`                          |
| Mac Catalyst     | `net9.0-maccatalyst`                  |
| Windows          | `net9.0-windows10.0.19041.0`          |

## Next steps

- 📦 **[Installation]** — add the NuGet package and wire up DI.
- 🚀 **[Getting Started]** — minimal app that navigates between two pages.
- 🧭 **[Navigation]** — full reference for the relative/absolute builders.
- 🧩 **[Page Registration]** — register MauiReactor components and classic MAUI pages.
- 🔄 **[Lifecycle Hooks]** — entering / appearing / disappearing / leaving / guards.
- 📨 **[Navigation Intents]** — pass data and return results with `AwaitableIntent<T>`.
- 🗂 **[Tabs & Flyout]** — multi-section Shell hierarchies.
- 🏆 **[Best Practices]** — DI, AOT, leak detection.
- 🩺 **[Troubleshooting]** — diagnose common navigation/lifecycle/leak issues.
- 📱 **[Sample App]** — tour the runnable sample in `sample/`.

[Installation]: Installation
[Getting Started]: Getting-Started
[Navigation]: Navigation
[Page Registration]: Page-Registration
[Lifecycle Hooks]: Lifecycle-Hooks
[Navigation Intents]: Navigation-Intents
[Tabs & Flyout]: Tabs-and-Flyout
[Best Practices]: Best-Practices
[Troubleshooting]: Troubleshooting
[Sample App]: Sample-App

## Project status

- **NuGet package:** `NaluNavigation.Reactor`
- **Target:** .NET 9 MAUI · MauiReactor 3.0.x · C# `latest` · `Nullable` enabled · AOT-compatible.
- **License & contributing:** see the repository root for license info; contributions welcome via PR.
