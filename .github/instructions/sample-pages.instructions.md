---
applyTo: 'sample/MauiProgram.cs,sample/App.cs,sample/Features/**/*.cs'
---

# Sample app: pages, registration, navigation (Nalu.Reactor.Navigation)

Full detail: [`ai/skills/add-page.md`](../../ai/skills/add-page.md) and
[`ai/skills/add-navigation.md`](../../ai/skills/add-navigation.md).

## Adding a MauiReactor page (preferred path)

1. **Register** in `sample/MauiProgram.cs`:
   ```csharp
   .UseNaluNavigation(config => config
       .AddComponent<NewPage>())
   ```
   `AddComponent<T>()` asserts `T : MauiReactor.Component`, registers `T` as **scoped**, maps `T → T`.
2. **For a root/flyout/tab page** declare a `ShellContent` in `sample/App.cs`:
   ```csharp
   ShellContent("New").Set(Nalu.NavigationInfo.Navigation.PageTypeProperty, typeof(NewPage))
   ```
   Segment name (`"New"`) must be unique. Never `new` a component inside ShellContent.
3. **Three partial files** under `sample/Features/<Feature>/`:
   - `NewPage.cs` — `Render()` + behavior + lifecycle hooks (on the component).
   - `NewPage.state.cs` — `NewPageState`.
   - `NewPage.props.cs` — `NewPageProps` (the navigation intent; omit if no inbound data).

## Navigation

- Always via `INavigationService.GoToAsync` — never raw `Shell.GoToAsync`.
- Relative: `Navigation.Relative().Push<T>()` / `.Pop()` / `.PopTo<T>()`.
- Absolute: `Navigation.Absolute().Root<T>()` (use `Root<T>()`, not the obsolete `ShellContent<T>()`).
- Pass data with `.WithIntent(props)`. Return values via `AwaitableIntent<T>` + `ResolveIntentAsync<TPage,TResult>`.
- Lifecycle hooks run on the **component** for MauiReactor pages. See
  [`ai/skills/implement-lifecycle.md`](../../ai/skills/implement-lifecycle.md).
