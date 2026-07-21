# Troubleshooting

Common symptoms, root causes, and fixes.

## Navigation silently does nothing

| Likely cause                                                          | Fix                                                                 |
|-----------------------------------------------------------------------|---------------------------------------------------------------------|
| `Shell` isn't wrapped in `NavigationHost`                             | Wrap it: `new NavigationHost(() => Shell(...))`.                    |
| Target page isn't registered                                          | Add it via `config.AddComponent<T>()` / `AddPage<TModel,TPage>()`.  |
| `ShellContent` is missing the `PageTypeProperty` for a root page      | Add `.Set(Nalu.NavigationInfo.Navigation.PageTypeProperty, typeof(TPage))`. |
| An `ILeavingGuard` returned `false`                                   | Check the return value of `GoToAsync` (`Task<bool>`).               |
| You called `Shell.GoToAsync` directly instead of the engine           | Switch to `INavigationService.GoToAsync`.                           |

## `InvalidOperationException: …intent…`

> *"The intent type X does not match the target page's IAppearingAware<TIntent>."*

- The intent type passed to `.WithIntent(...)` must match the generic argument of the target page's
  `IAppearingAware<T>` / `IEnteringAware<T>`.
- If the target page takes no inbound data, use the non-generic `IAppearingAware` and drop `WithIntent`.

## `InvalidOperationException: …route…`

> *"Route 'X' is unreachable."*

- The page isn't registered, or
- You tried to `Pop()` from a page that's already at the root of its section, or
- You tried `PopTo<T>()` but `T` isn't on the current stack.

## `ArgumentException: *must be a MauiReactor Component*`

`AddComponent<T>()` requires `T : MauiReactor.Component`. For a classic `ContentPage`, use
`AddPage<TPageModel, TPage>()` instead.

## `GoToAsync` returns `false`

An `ILeavingGuard.CanLeaveAsync` on the outgoing page returned `false`. Either:

- Let the user confirm and re-issue the navigation with
  `NavigationBehavior.IgnoreGuards` (or the composite `DefaultIgnoreGuards`), or
- Update the guard's logic so it returns `true` when appropriate.

## `AwaitableIntent<T>` never completes

The awaiter only completes when the picker page **leaves the stack**. Make sure your picker:

1. Calls `intent.SetResult(value)` (or `intent.SetException(ex)`), **and**
2. Pops itself via `Navigation.Relative().Pop()`.

If the picker just `SetResult`s without popping, the caller hangs.

## Leak detector warnings

Enable the leak detector in `Debug`:

```csharp
.WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)
```

A leak warning means a page/component wasn't disposed when it left the stack. Typical causes:

| Cause                                                  | Fix                                                                 |
|--------------------------------------------------------|---------------------------------------------------------------------|
| Event handler subscribed but never unsubscribed        | Implement `IDisposable` on the component and unsubscribe in `Dispose`. |
| Captured the page in a long-lived service / static     | Pass a weak reference or unhook explicitly.                          |
| `Task` running in the background holds the component   | Cancel the task via `CancellationToken` in `Dispose`.                |

## Hook doesn't fire

- Confirm the page is the registered target (registered component for `AddComponent<T>`, or the
  model for `AddPage<TModel, TPage>` — **not** the `ContentPage` itself).
- Confirm you actually navigated through `INavigationService.GoToAsync` — raw `Shell.GoToAsync`
  bypasses the engine.
- If you expected the non-generic `IAppearingAware` to fire but only defined the generic one (or
  vice versa), check your `NavigationIntentBehavior` (see [Configuration](Configuration)).

## Back button / gesture doesn't work

The engine wires a back `ICommand`; if back navigation is misbehaving:

- Make sure the page is on a section's navigation stack (root pages can't be popped).
- Check whether an `ILeavingGuard` is vetoing the leave.
- For custom back behavior, handle `Navigation.Relative().Pop()` in your own command.

## Still stuck?

1. Run the **sample app** in `sample/` — it exercises most features and is a known-good baseline.
2. Search the existing tests under `tests/` for the scenario you're after.
3. Open an issue on the repository with a minimal repro.
