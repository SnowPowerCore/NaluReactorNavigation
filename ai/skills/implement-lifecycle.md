# Skill: Implement page lifecycle hooks

> **When to use:** the task is "do X when the page appears/disappears", "ask the user before leaving",
> "run code when the page enters the stack", or you see `IAppearingAware` / `ILeavingGuard` in a request.

## Where hooks run

- **MauiReactor components** registered via `AddComponent<T>()` → hooks run on the **component** instance.
- **Classic MAUI pages** registered via `AddPage<TModel, TPage>()` → hooks run on the **page model**.

The engine (`NavigationService`) inspects the active target for these interfaces and calls them at
the right moment. All hooks return `ValueTask`.

## The five interfaces (all in `Nalu.Interfaces`)

### `IEnteringAware` / `IEnteringAware<TIntent>`
Called when the page **enters** the navigation stack (before it's displayed).

```csharp
public partial class DetailPage : Component<DetailPageState, DetailProps>, IEnteringAware<DetailProps>
{
    public ValueTask OnEnteringAsync(DetailProps intent)
    {
        // prefetch / set up state from the intent before render
        State.Id = intent?.Id ?? 0;
        return ValueTask.CompletedTask;
    }
}
```

### `IAppearingAware` / `IAppearingAware<TIntent>`
Called when the page **appears** on screen (every time it becomes visible).

```csharp
public ValueTask OnAppearingAsync()           // no intent
public ValueTask OnAppearingAsync(MyIntent i) // with intent
```

### `IDisappearingAware`
Called when the page **disappears** from screen (every time it's hidden).

```csharp
public ValueTask OnDisappearingAsync() => ValueTask.CompletedTask;
```

### `ILeavingAware`
Called when the page is about to be **removed** from the stack (final leave, not transient hide).

```csharp
public ValueTask OnLeavingAsync() => ValueTask.CompletedTask;
```

### `ILeavingGuard`
Called to **decide** whether the page may leave. Return `false` to **cancel** the navigation.

```csharp
public partial class EditPage : Component<...>, ILeavingGuard
{
    public async ValueTask<bool> CanLeaveAsync()
    {
        if (!State.Dirty) return true;
        return await _dialogs.ConfirmAsync("Discard changes?");
    }
}
```

`INavigationService.GoToAsync` returns **`false`** when any guard vetoes the leave.

## Generic vs non-generic intent hooks

Both `IEnteringAware` and `IAppearingAware` have a non-generic and a generic form:

| Form                       | Fires when                                            |
|----------------------------|-------------------------------------------------------|
| `IAppearingAware`          | Page appears **without** an intent.                   |
| `IAppearingAware<TIntent>` | Page appears **with** an intent of type `TIntent`.    |

Which one fires depends on `NavigationIntentBehavior` (configured via
`WithNavigationIntentBehavior`):

- **`Fallthrough`** (default): if an intent is present but only the non-generic hook exists,
  the non-generic hook still runs.
- **`Strict`**: when an intent is present, **only** the matching generic hook runs; the non-generic
  one is skipped.

## Interface combinations to know

- A page can implement several at once (e.g. `IAppearingAware<T>`, `IDisappearingAware`, `ILeavingGuard`).
- `ILeavingGuard.CanLeaveAsync` is evaluated **before** `ILeavingAware.OnLeavingAsync`.
- Pass `NavigationBehavior.IgnoreGuards` (or the `DefaultIgnoreGuards` composite) to bypass guards
  programmatically — e.g. after the user confirmed "discard".

## Anti-patterns

- ❌ Don't perform navigation **inside** `OnAppearingAsync` unless you really must — it can recurse
  through the engine's semaphore. If you must, dispatch it off the current frame.
- ❌ Don't block on `.Result` / `.Wait()` inside hooks — they're `async`. Return a `ValueTask`.
- ❌ Don't rely on `OnLeavingAsync` for cleanup that must always run; use `IDisposable` on the
  component (the engine + leak detector track disposal).

## Checklist

- [ ] Hooks return `ValueTask` (synchronous work → `ValueTask.CompletedTask`).
- [ ] Picked the correct intent-aware interface variant for the configured behavior.
- [ ] Guard (`ILeavingGuard`) returns `true` to allow leaving, `false` to cancel.
- [ ] No blocking `.Result`/`.Wait()` calls.
