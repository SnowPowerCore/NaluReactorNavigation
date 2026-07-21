# Skill: Wire up navigation

> **When to use:** the task involves navigating between pages — "go to page X", "go back",
> "switch tab/flyout", "reset to root", or building a `INavigationInfo` request.

## The single entry point

All navigation goes through `INavigationService.GoToAsync(INavigationInfo)`:

```csharp
[Inject] private readonly INavigationService _navigation;

await _navigation.GoToAsync(Nalu.NavigationInfo.Navigation.Relative().Push<SecondPage>());
```

`GoToAsync` returns `Task<bool>`: **`true`** if the navigation completed, **`false`** if a
`ILeavingGuard` blocked it. It throws `InvalidOperationException` for unreachable routes or
intent-mismatched targets.

Never call `Shell.GoToAsync(...)` directly — bypass the engine and you lose lifecycle hooks,
intents, and leak tracking.

## Two navigation flavors

### Relative — `Navigation.Relative()`

Operates on the **current** section's navigation stack.

```csharp
using Nalu.NavigationInfo;

Navigation.Relative().Push<DetailPage>()             // push one page
Navigation.Relative().Push<DetailPage>().Push<SubPage>() // push two
Navigation.Relative().Pop()                          // pop current page
Navigation.Relative().Pop().Pop()                    // pop two
Navigation.Relative().PopTo<RootPage>()              // pop until RootPage is on top
```

The builder is **fluent and typed**: after `Push<T>()` you can keep pushing; after `Pop()` you can
pop again or push.

### Absolute — `Navigation.Absolute()`

Replaces the shell structure (switches flyout item / tab / root content) and may also push pages on top.

```csharp
Navigation.Absolute().Root<HomePage>()               // go to the Home root content
Navigation.Absolute().Root<TabTwoPage>()             // switch flyout item
Navigation.Absolute().Root<DetailPage>().Add<SubPage>() // go to root + push SubPage
Navigation.Absolute().Root<HomePage>("customRoute")  // root whose ShellContent uses a custom Route
```

> `ShellContent<TPage>()` on the absolute builder is **obsolete** — use `Root<TPage>()`.

## Passing data: intents

Attach an intent object that the target page receives via its lifecycle hook:

```csharp
Navigation.Relative().Push<SecondPage>().WithIntent(new SecondPageProps { Id = 42 })
```

See `use-intents.md` for the full intent model and `AwaitableIntent<T>` for result-returning trips.

## Behavior flags

Pass an optional `NavigationBehavior` to override defaults:

```csharp
Navigation.Relative(NavigationBehavior.Immediate).Push<FastPage>()
Navigation.Absolute(NavigationBehavior.DefaultIgnoreGuards).Root<LoginPage>()
```

Key flags (combinable, they're `[Flags]`):

| Flag                          | Effect                                                                 |
|-------------------------------|------------------------------------------------------------------------|
| `PopAllPagesOnItemChange`     | Clear nav stack when switching `ShellItem` (part of most defaults).    |
| `PopAllPagesOnSectionChange`  | Clear nav stack when switching `ShellSection` (tab).                   |
| `IgnoreGuards`                | Skip `ILeavingGuard.CanLeaveAsync` checks.                             |
| `Immediate`                   | Skip the 60 ms touch-debounce delay.                                   |
| `DefaultIgnoreGuards`         | `IgnoreGuards | PopAllPagesOnItemChange`.                              |
| `DefaultImmediate`            | `Immediate | PopAllPagesOnItemChange`.                                 |
| `DefaultImmediateIgnoreGuards`| All three combined.                                                    |

## Going back

- `Navigation.Relative().Pop()` — pop the top page.
- The engine also wires a back `ICommand`; the platform back gesture/ button triggers it.

## Putting it together (sample pattern)

From `sample/Features/Home/HomePage.cs`:

```csharp
private Task NavigateToSecondPageAsync() =>
    _navigation.GoToAsync(
        Navigation.Relative().Push<SecondPage>().WithIntent(new SecondPageProps { Id = 42 }));
```

## Checklist

- [ ] Used `INavigationService.GoToAsync`, never raw `Shell.GoToAsync`.
- [ ] Picked `Relative` (current stack) vs `Absolute` (switch root/flyout/tab).
- [ ] Used `Root<T>()`, not the obsolete `ShellContent<T>()`, for absolute roots.
- [ ] Passed data via `.WithIntent(...)`, not constructor args.
- [ ] Awaited the result and handled `false` if a guard could block.
