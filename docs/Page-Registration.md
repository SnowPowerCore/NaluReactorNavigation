# Page Registration

You must register **every** routed page/component with the `NavigationConfigurator`. The library
supports two kinds of pages.

| Kind                          | Register with                              | Lifecycle hooks run on…     |
|-------------------------------|--------------------------------------------|------------------------------|
| MauiReactor `Component`       | `config.AddComponent<TComponent>()`        | the **component** instance   |
| Classic MAUI `ContentPage`    | `config.AddPage<TPageModel, TPage>()`      | the **page model** instance  |

> **Preferred path:** MauiReactor components. The sample app uses them exclusively.

## Register a MauiReactor component

```csharp
builder.UseNaluNavigation(config => config
    .AddComponent<HomePage>()
    .AddComponent<DetailPage>());
```

`AddComponent<T>()`:

- Asserts `T` derives from `MauiReactor.Component` (otherwise throws `ArgumentException` with
  `"*must be a MauiReactor Component*"`).
- Registers `T` as a **scoped** service (one instance per navigation scope).
- Records `T → T` in `INavigationConfiguration.Mapping`.

## Register a classic MAUI page

If you have an existing `ContentPage` subclass and its view-model, use the two-type overload:

```csharp
.AddPage<DetailPageModel, DetailPage>()
```

Lifecycle hooks (`IAppearingAware`, `ILeavingGuard`, …) will be called on the **model**, not on
the page itself. This lets you keep your MAUI pages XAML-only and put navigation logic in the model.

## Declaring a root/flyout/tab page

Root pages (those that back a `ShellContent`) also need a `ShellContent` entry in `App.cs`:

```csharp
new NavigationHost(() =>
    Shell(
        FlyoutItem("Home",
            ShellContent("Home")
                .Set(Nalu.NavigationInfo.Navigation.PageTypeProperty, typeof(HomePage))
        )
    )
);
```

The string passed to `ShellContent("Home")` is the **route segment** used by absolute navigation.
It must be unique across the Shell.

> **Pushed pages** (added to an existing section's nav stack via `Navigation.Relative().Push<T>()`)
> do **not** need a `ShellContent` — only roots do.

## Never `new` your routed page

❌ **Wrong**:

```csharp
ShellContent("Home", () => new HomePage())   // bypasses the engine
```

✅ **Right**:

```csharp
ShellContent("Home")
    .Set(Nalu.NavigationInfo.Navigation.PageTypeProperty, typeof(HomePage))
```

Using `PageTypeProperty` is what lets the engine intercept the navigation, instantiate the
component from a DI scope, run lifecycle hooks, and deliver intents.

## MauiReactor page file convention

The sample app splits each MauiReactor page into **three partial files** — keep the split when you
add a new one:

| File                  | Contains                                                            |
|-----------------------|---------------------------------------------------------------------|
| `HomePage.cs`         | `Render()` and event handlers; implements lifecycle interfaces.     |
| `HomePage.state.cs`   | The `HomePageState` class — the page's mutable state.               |
| `HomePage.props.cs`   | The `HomePageProps` class — the **navigation intent** type.         |

> If the page takes no inbound data you can drop the `*Props` class and use the non-generic
> `Component<TState>` base + the non-generic `IAppearingAware`.

## Checklist

- [ ] Every routed page is registered via `AddComponent<T>()` or `AddPage<TModel, TPage>()`.
- [ ] Each root page has a unique `ShellContent` route segment in `App.cs`.
- [ ] Pushed pages have **no** `ShellContent` entry.
- [ ] No `new`-ing of components inside `ShellContent` — `PageTypeProperty` is used instead.
- [ ] Lifecycle hook signatures match [Lifecycle Hooks](Lifecycle-Hooks).
