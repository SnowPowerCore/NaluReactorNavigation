# Installation

## Prerequisites

- **.NET 9 SDK** with the **MAUI workload** installed (`dotnet workload install maui`).
- A **.NET MAUI** project targeting one or more of: `net9.0-android`, `net9.0-ios`,
  `net9.0-maccatalyst`, `net9.0-windows10.0.19041.0`.
- **MauiReactor** `3.0.x` set up in your app (see the [MauiReactor docs](https://github.com/adospace/reactorui-maui)).

## 1. Install the NuGet package

**.NET CLI:**

```powershell
dotnet add package NaluNavigation.Reactor
```

**Package Manager Console:**

```powershell
Install-Package NaluNavigation.Reactor
```

If your repository uses **Central Package Management** (`Directory.Packages.props`), add the entry
there once and reference it from your project:

```xml
<!-- Directory.Packages.props -->
<ItemGroup>
  <PackageVersion Include="NaluNavigation.Reactor" Version="<latest>" />
  <PackageVersion Include="Reactor.Maui" Version="3.0.*" />
</ItemGroup>
```

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <PackageReference Include="NaluNavigation.Reactor" />
  <PackageReference Include="Reactor.Maui" />
</ItemGroup>
```

> 💡 Find the latest version on [nuget.org/packages/NaluNavigation.Reactor](https://www.nuget.org/packages/NaluNavigation.Reactor).

## 2. Call `UseNaluNavigation` in `MauiProgram.cs`

```csharp
using MauiReactor;
using Nalu.Extensions;

var builder = MauiApp.CreateBuilder();

builder
    .UseMauiReactorApp<App>()
    .UseNaluNavigation(config => config
        .AddComponent<HomePage>()
        .AddComponent<SecondPage>()
        // ...register every routed page here...
        .WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)
    );

return builder.Build();
```

`UseNaluNavigation` registers:

| Service                            | Lifetime    | Purpose                                       |
|------------------------------------|-------------|-----------------------------------------------|
| `INavigationConfiguration`         | Singleton   | Page → component map, leak detector state.    |
| `INavigationService`               | Singleton   | The navigation engine (`GoToAsync`).          |
| `INavigationServiceProvider`       | Scoped      | Resolves the active page/props per navigation.|
| Each registered page/component     | Scoped      | One instance per navigation scope.            |

## 3. Wrap your Shell in `NavigationHost`

In your root `App` component (the one passed to `UseMauiReactorApp<TApp>`), wrap the MAUI `Shell`
in `NavigationHost` and tag each `ShellContent` with the `PageTypeProperty`:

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

> ⚠️ **Never** `new` your routed page directly inside `ShellContent`. Always declare the backing
> component through `Navigation.PageTypeProperty` — that's how the engine knows which component
> to instantiate for that route.

## 4. Inject `INavigationService` and navigate

```csharp
using Nalu.Interfaces;
using Nalu.NavigationInfo;

public partial class HomePage : Component
{
    [Inject] private readonly INavigationService _navigation;

    private Task GoAsync() =>
        _navigation.GoToAsync(Navigation.Relative().Push<SecondPage>());
}
```

✅ You're set! Head to **[Getting Started](Getting-Started)** for a complete walkthrough.

## Troubleshooting the install

| Symptom                                                     | Fix                                                                          |
|-------------------------------------------------------------|------------------------------------------------------------------------------|
| `The type or namespace 'Nalu' could not be found`           | Add `using Nalu.Extensions;` / `using Nalu.Interfaces;` / `using Nalu.NavigationInfo;`. |
| `UseNaluNavigation` not found                               | Ensure `Nalu.Extensions` is imported and the package is referenced.         |
| Navigation silently does nothing                            | Check that `Shell` is wrapped in `NavigationHost` (see step 3).             |
| `ArgumentException: *must be a MauiReactor Component*`      | `AddComponent<T>()` requires `T : MauiReactor.Component`. Use `AddPage<TModel,TPage>()` for classic `ContentPage`. |
