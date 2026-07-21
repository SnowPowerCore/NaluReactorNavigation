---
applyTo: 'src/Interfaces/**/*.cs,src/Extensions/NaluNavigationServiceExtensions.cs,sample/Features/**/*.cs'
---

# Lifecycle hooks & intents (Nalu.Reactor.Navigation)

Full detail: [`ai/skills/implement-lifecycle.md`](../../ai/skills/implement-lifecycle.md) and
[`ai/skills/use-intents.md`](../../ai/skills/use-intents.md).

## Lifecycle interfaces (all in `Nalu.Interfaces`, all return `ValueTask`)

| Interface                     | Fires when                                            |
|-------------------------------|-------------------------------------------------------|
| `IEnteringAware` / `<TIntent>`| Page enters the stack (before display).               |
| `IAppearingAware` / `<TIntent>` | Page appears on screen (every time).                |
| `IDisappearingAware`          | Page disappears from screen.                          |
| `ILeavingAware`               | Page is being removed from the stack.                 |
| `ILeavingGuard`               | Asks `CanLeaveAsync() → bool`; `false` cancels nav.   |

- Implement on the **component** (MauiReactor) or the **page model** (classic `AddPage<...>`).
- Generic-vs-non-generic hook selection is governed by `NavigationIntentBehavior`
  (`Fallthrough` = default; `Strict` = only the intent-typed hook fires when an intent is present).
- `ILeavingGuard` runs **before** `ILeavingAware`. Bypass with `NavigationBehavior.IgnoreGuards`.

## Intents

- Attach with `.WithIntent(obj)`; type must match the target's `IAppearingAware<TIntent>` /
  `IEnteringAware<TIntent>` exactly, otherwise `InvalidOperationException`.
- For result-returning trips, derive the intent from `AwaitableIntent<T>` (`Nalu.Interfaces`).
  Caller uses `_navigation.ResolveIntentAsync<TPage, TResult>(intent)` (extension in `Nalu.Extensions`).
- Resolving page calls `intent.SetResult(value)` (or `SetException(ex)`) **and** pops.
  The awaiter only completes on leave; omitting `SetResult` yields `default(TResult)`.

## Anti-patterns

- Don't navigate inside `OnAppearingAsync` on the same frame (reentrancy) — dispatch it.
- Don't `.Result` / `.Wait()` inside hooks.
- Don't use `IDisposable` cleanup as a substitute for `ILeavingAware` if you need a deterministic
  leave event — they're separate concerns and the leak detector watches `Dispose`.
