# Sample App

The `sample/` project is a runnable .NET MAUI app that exercises the full feature set of
Nalu.Reactor.Navigation. Use it as a known-good reference implementation.

## What's in it

```
sample/
├── App.cs                 ← root component: NavigationHost + Shell hierarchy
├── MauiProgram.cs         ← DI registration: UseNaluNavigation(config => …)
├── Platforms/             ← Android / iOS / MacCatalyst / Windows / Tizen
├── Properties/            ← launchSettings.json
├── Resources/             ← AppIcon, Fonts, Images, Raw, Splash, Styles
└── Features/
    ├── Home/              ← HomePage (root flyout item)
    ├── Second/            ← SecondPage (pushed, receives an intent)
    ├── Third/             ← ThirdPage
    ├── TabTwo/            ← TabTwoPage (root of a flyout item)
    ├── TabThree/          ← TabThreePage (root of a flyout item)
    └── Settings/          ← SettingsPage (root of a flyout item)
```

Each MauiReactor page is split into three partial files (see [Page Registration](Page-Registration)):

- `XxxPage.cs` — `Render()` + behavior + lifecycle interface implementations.
- `XxxPage.state.cs` — the `XxxPageState` class (mutable page state).
- `XxxPage.props.cs` — the `XxxPageProps` class (the navigation intent type).

## How to run it

```powershell
# Windows
dotnet build sample/Nalu.Reactor.Navigation.Sample.csproj -f net9.0-windows10.0.19041.0
dotnet run   --project sample/Nalu.Reactor.Navigation.Sample.csproj -f net9.0-windows10.0.19041.0

# Android (emulator or device)
dotnet build sample/Nalu.Reactor.Navigation.Sample.csproj -f net9.0-android
dotnet run   --project sample/Nalu.Reactor.Navigation.Sample.csproj -f net9.0-android

# iOS / MacCatalyst (from macOS with Xcode)
dotnet build sample/Nalu.Reactor.Navigation.Sample.csproj -f net9.0-ios
```

> Set the **startup project** to `Nalu.Reactor.Navigation.Sample` in your IDE, then choose a target
> framework and run.

## What to look at first

| You want to learn…                       | Read this                                                        |
|------------------------------------------|------------------------------------------------------------------|
| How the Shell hierarchy is declared      | `App.cs` — `NavigationHost(() => Shell(FlyoutItem(...)))`.       |
| How pages are registered                 | `MauiProgram.cs` — `UseNaluNavigation(config => config…)`.       |
| How a page receives an intent            | `Features/Second/SecondPage.cs` — `IAppearingAware<…>`.          |
| How a page pushes another page           | `Features/Home/HomePage.cs` — `_navigation.GoToAsync(...)`.      |
| How a root page is wired                 | `App.cs` — `ShellContent("Home").Set(PageTypeProperty, …)`.      |

## What it demonstrates

- ✅ MauiReactor component pages (the three-file split).
- ✅ Multiple flyout items (`Home`, `Second Tab`, `Three Tab`, `Settings`).
- ✅ Push navigation with strongly-typed intents.
- ✅ Leak detector enabled when a debugger is attached
  (`WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)`).

## Relationship to the docs

Each page in this documentation has a corresponding concept demonstrated in the sample. When in
doubt, search the sample for the API name you're reading about — it's the fastest way to see a
real, working call site.

## Modifying the sample

When you add a new page to the sample:

1. Create three partial files under `sample/Features/<Feature>/` (see [Page Registration](Page-Registration)).
2. Register the component in `sample/MauiProgram.cs`.
3. If it's a root page, add a `ShellContent` entry in `sample/App.cs`.
4. Build and run.

The sample is also the easiest way to reproduce a question for an issue — strip it down to the
failing case and attach it.
