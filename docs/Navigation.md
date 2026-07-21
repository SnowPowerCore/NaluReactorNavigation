# Navigation

**All navigation goes through one entry point:** `INavigationService.GoToAsync(INavigationInfo)`.

```csharp
[Inject] private readonly INavigationService _navigation;

await _navigation.GoToAsync(Nalu.NavigationInfo.Navigation.Relative().Push<DetailPage>());
```

`GoToAsync` returns `Task<bool>`:

- **`true`** — navigation completed.
- **`false`** — an `ILeavingGuard` blocked the leave.
- throws **`InvalidOperationException`** — unreachable route, or intent type mismatch with the target.

> ⚠️ **Never call `Shell.GoToAsync(...)` directly.** Bypassing `INavigationService` skips lifecycle
> hooks, intent delivery, and leak tracking.

## Building an `INavigationInfo`

`Nalu.NavigationInfo.Navigation` exposes two fluent entry points:

```csharp
using Nalu.NavigationInfo;

Navigation.Relative()   // operates on the current section's navigation stack
Navigation.Absolute()   // switches the ShellItem/ShellSection/root and may push on top
```

## Relative navigation

`Navigation.Relative()` mutates the **current** section's stack.

```csharp
Navigation.Relative().Push<DetailPage>()                  // push one page
Navigation.Relative().Push<DetailPage>().Push<SubPage>()  // push two pages
Navigation.Relative().Pop()                               // pop the top page
Navigation.Relative().Pop().Pop()                         // pop two pages
Navigation.Relative().PopTo<RootPage>()                   // pop until RootPage is on top
```

The builder is **fluent and typed**: after `Push<T>()` you can keep pushing; after `Pop()` you can
pop again or push.

## Absolute navigation

`Navigation.Absolute()` replaces the shell structure (switches flyout item / tab / root content)
and may also push pages on top.

```csharp
Navigation.Absolute().Root<HomePage>()                    // go to the Home root content
Navigation.Absolute().Root<TabTwoPage>()                  // switch flyout item
Navigation.Absolute().Root<DetailPage>().Add<SubPage>()   // root + push SubPage
Navigation.Absolute().Root<HomePage>("customRoute")       // root whose ShellContent uses a custom Route
```

> `ShellContent<TPage>()` on the absolute builder is **obsolete** — use `Root<TPage>()`.

## Passing data: intents

Attach an intent object that the target page receives via its lifecycle hook:

```csharp
Navigation.Relative()
            .Push<SecondPage>()
            .WithIntent(new SecondPageProps { Id = 42 });
```

See [Navigation Intents](Navigation-Intents) for the full model and `AwaitableIntent<T>`.

## Behavior flags

Pass an optional `NavigationBehavior` to override defaults:

```csharp
Navigation.Relative(NavigationBehavior.Immediate).Push<FastPage>()
Navigation.Absolute(NavigationBehavior.DefaultIgnoreGuards).Root<LoginPage>()
```

`NavigationBehavior` is `[Flags]` — combine values with `|`.

| Flag                          | Effect                                                                 |
|-------------------------------|------------------------------------------------------------------------|
| `PopAllPagesOnItemChange`     | Clear nav stack when switching `ShellItem` (part of most defaults).    |
| `PopAllPagesOnSectionChange`  | Clear nav stack when switching `ShellSection` (tab).                   |
| `IgnoreGuards`                | Skip `ILeavingGuard.CanLeaveAsync` checks.                             |
| `Immediate`                   | Skip the 60 ms touch-debounce delay.                                   |
| `DefaultIgnoreGuards`         | `IgnoreGuards \| PopAllPagesOnItemChange`.                             |
| `DefaultImmediate`            | `Immediate \| PopAllPagesOnItemChange`.                                |
| `DefaultImmediateIgnoreGuards`| All three combined.                                                    |

## Going back

- `Navigation.Relative().Pop()` — pop the top page.
- The engine also wires a back `ICommand`; the platform back gesture / button triggers it.

## Putting it together

```csharp
private Task OpenDetailAsync(int id) =>
    _navigation.GoToAsync(
        Navigation.Relative()
                  .Push<DetailPage>()
                  .WithIntent(new DetailPageProps { Id = id }));
```

## Common mistakes

- ❌ Using raw `Shell.GoToAsync("route")` — loses intents, lifecycle, leak tracking.
- ❌ Passing data through constructor args / static state — use `.WithIntent(...)`.
- ❌ Using `ShellContent<TPage>()` for absolute roots — it's obsolete; use `Root<TPage>()`.
- ❌ Forgetting to `await` — `GoToAsync` returns `Task<bool>`; an unawaited task may run concurrent
  navigations (the engine serializes through an internal semaphore, but you'll lose the result).

## Checklist

- [ ] Used `INavigationService.GoToAsync`, never raw `Shell.GoToAsync`.
- [ ] Picked `Relative` (current stack) vs `Absolute` (switch root/flyout/tab).
- [ ] Used `Root<T>()`, not the obsolete `ShellContent<T>()`, for absolute roots.
- [ ] Passed data via `.WithIntent(...)`, not constructor args.
- [ ] Awaited the result and handled `false` if a guard could block.
