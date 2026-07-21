# Getting Started

This walkthrough builds a minimal two-page MAUI app with MauiReactor + Nalu.Reactor.Navigation.
By the end you'll have a `Home` page that pushes a `Second` page with a strongly-typed payload,
and the `Second` page pops back.

> Assumes you've finished [Installation](Installation).

## 1. Create the `Home` page

Following the convention used in the sample app, split each MauiReactor page into **three partial
files**: render+behavior, state, and props (the intent type).

**`Features/Home/HomePage.cs`** — render + behavior:

```csharp
using MauiReactor;
using MauiReactor.Parameters;
using Nalu.Interfaces;
using Nalu.NavigationInfo;

namespace YourApp.Features.Home;

public partial class HomePage : Component<HomePageState, HomePageProps>, IAppearingAware<HomePageProps>
{
    [Inject] private readonly INavigationService _navigation;

    public override VisualNode Render() =>
        ContentPage("Home",
            VStack(
                Label($"Counter = {State.Counter}"),
                Button("Go to second").OnClicked(OnGoToSecond)
            )
        );

    public ValueTask OnAppearingAsync(HomePageProps intent)
    {
        if (intent is not null) State.Counter = intent.InitialCounter;
        return ValueTask.CompletedTask;
    }

    private Task OnGoToSecond() =>
        _navigation.GoToAsync(
            Navigation.Relative()
                      .Push<SecondPage>()
                      .WithIntent(new SecondPageProps { Id = State.Counter }));
}
```

**`Features/Home/HomePage.state.cs`**:

```csharp
namespace YourApp.Features.Home;

public class HomePageState
{
    public int Counter { get; set; }
}
```

**`Features/Home/HomePage.props.cs`**:

```csharp
namespace YourApp.Features.Home;

public class HomePageProps
{
    public int InitialCounter { get; set; }
}
```

## 2. Create the `Second` page

**`Features/Second/SecondPage.cs`**:

```csharp
using MauiReactor;
using Nalu.Interfaces;
using Nalu.NavigationInfo;

namespace YourApp.Features.Second;

public partial class SecondPage : Component<SecondPageState, SecondPageProps>, IAppearingAware<SecondPageProps>
{
    [Inject] private readonly INavigationService _navigation;

    public override VisualNode Render() =>
        ContentPage("Second",
            VStack(
                Label($"Received Id = {State.Id}"),
                Button("Back").OnClicked(() => _navigation.GoToAsync(Navigation.Relative().Pop()))
            )
        );

    public ValueTask OnAppearingAsync(SecondPageProps intent)
    {
        State.Id = intent?.Id ?? 0;
        return ValueTask.CompletedTask;
    }
}
```

**`Features/Second/SecondPage.state.cs`**:

```csharp
namespace YourApp.Features.Second;

public class SecondPageState
{
    public int Id { get; set; }
}
```

**`Features/Second/SecondPage.props.cs`**:

```csharp
namespace YourApp.Features.Second;

public class SecondPageProps
{
    public int Id { get; set; }
}
```

## 3. Register the pages

**`MauiProgram.cs`**:

```csharp
using MauiReactor;
using Nalu.Extensions;
using YourApp.Features.Home;
using YourApp.Features.Second;

var builder = MauiApp.CreateBuilder();

builder
    .UseMauiReactorApp<App>()
    .UseNaluNavigation(config => config
        .AddComponent<HomePage>()
        .AddComponent<SecondPage>());

return builder.Build();
```

## 4. Declare the root Shell

**`App.cs`** — only root pages need a `ShellContent`. Pushed pages (like `SecondPage`) live on
the Home section's stack and need no entry here.

```csharp
using MauiReactor;
using Nalu.NavigationInfo;
using YourApp.Features.Home;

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

## 5. Run

```powershell
dotnet build
dotnet run --project YourApp.csproj
```

Tap **"Go to second"** → the `SecondPage` appears with `Received Id = …`, then tap **"Back"**.

## What just happened?

1. `Navigation.Relative().Push<SecondPage>().WithIntent(...)` built an `INavigationInfo`.
2. `INavigationService.GoToAsync(...)` translated that into a Shell route and called `Shell.GoToAsync`.
3. On arrival, the engine resolved `SecondPage` from a **scoped** DI scope and invoked
   `IAppearingAware<SecondPageProps>.OnAppearingAsync(intent)` with your props object.
4. `Navigation.Relative().Pop()` popped back to `HomePage`.

## Where to go next

- 🧭 **[Navigation](Navigation)** — push/pop chains, absolute navigation, behavior flags.
- 📨 **[Navigation Intents](Navigation-Intents)** — return a result with `AwaitableIntent<T>`.
- 🔄 **[Lifecycle Hooks](Lifecycle-Hooks)** — entering / leaving / leaving-guard.
- 🗂 **[Tabs & Flyout](Tabs-and-Flyout)** — multi-section apps.
