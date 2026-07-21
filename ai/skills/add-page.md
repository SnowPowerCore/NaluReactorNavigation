# Skill: Add a new page/component

> **When to use:** the task is "add a new page/screen", "add a new feature page", "register a new
> component", or you're scaffolding a new screen in the sample app.

## Two registration paths

This library supports **two** kinds of pages. Pick the right one.

| Kind                          | Register with                              | Lifecycle hooks run on…     |
|-------------------------------|--------------------------------------------|------------------------------|
| MauiReactor `Component`       | `config.AddComponent<TComponent>()`        | the **component** instance   |
| Classic MAUI `ContentPage`    | `config.AddPage<TPageModel, TPage>()`      | the **page model** instance  |

MauiReactor components are the preferred path in this repo (the sample uses them).

## Step-by-step: add a MauiReactor component page

### 1. Register the component in `sample/MauiProgram.cs`

```csharp
builder.UseNaluNavigation(config => config
    .AddComponent<HomePage>()
    .AddComponent<NewPage>()        // ← add this
    // ...
);
```

`AddComponent<T>()`:
- asserts `T` derives from `MauiReactor.Component` (otherwise throws `ArgumentException` with
  `"*must be a MauiReactor Component*"`),
- registers `T` as a **scoped** service,
- maps `T → T` in `INavigationConfiguration.Mapping`.

### 2. (If it's a root/flyout/tab page) declare a `ShellContent`

In `sample/App.cs` inside `NavigationHost(() => Shell(...))`:

```csharp
FlyoutItem("New",
    ShellContent("New")
        .Set(NavigationInfo.Navigation.PageTypeProperty, typeof(NewPage))
)
```

The string passed to `ShellContent("New")` is the **route segment** used by absolute navigation.
It must be unique across the Shell.

> For pages that are **pushed** (not roots), skip step 2 — they live on a section's navigation stack.

### 3. Create the component, split into three partial files

Following the sample's convention under `sample/Features/<Feature>/`:

**`NewPage.cs`** — render + behavior:

```csharp
using MauiReactor;
using Nalu.Interfaces;

namespace Nalu.Reactor.Navigation.Sample.Features.New;

public partial class NewPage : Component<NewPageState, NewPageProps>, IAppearingAware<NewPageProps>
{
    [Inject]
    private readonly INavigationService _navigation;

    public override VisualNode Render() =>
        ContentPage(title: "New", children:
            VStack(
                Label($"Got id = {State.Id}"),
                Button("Back").OnClicked(() => _navigation.GoToAsync(Nalu.NavigationInfo.Navigation.Relative().Pop()))
            )
        );

    public ValueTask OnAppearingAsync(NewPageProps intent)
    {
        if (intent is not null) State.Id = intent.Id;
        return ValueTask.CompletedTask;
    }
}
```

**`NewPage.state.cs`** — the state class:

```csharp
namespace Nalu.Reactor.Navigation.Sample.Features.New;

public class NewPageState
{
    public int Id { get; set; }
}
```

**`NewPage.props.cs`** — the intent/props class:

```csharp
namespace Nalu.Reactor.Navigation.Sample.Features.New;

public class NewPageProps
{
    public int Id { get; set; }
}
```

> The props class is the **navigation intent** type. If the page takes no inbound data you can omit it
> and use the non-generic `Component<TState>` base + `IAppearingAware` (no generic).

### 4. Verify

- Build the sample: `dotnet build sample/Nalu.Reactor.Navigation.Sample.csproj`.
- If the page is a root, run the app and confirm the flyout/tab shows it.
- If the page is pushed, navigate to it from another page (see `add-navigation.md`).

## Checklist

- [ ] Registered via `AddComponent<T>()` / `AddPage<TModel, TPage>()`.
- [ ] `ShellContent` segment name is unique (root pages only).
- [ ] Three partial files created (MauiReactor components) or model + page pair (classic).
- [ ] No `new`-ing of the component inside ShellContent — `PageTypeProperty` is used instead.
- [ ] Lifecycle hook signatures match `implement-lifecycle.md`.
