# Skill: Troubleshoot navigation

> **When to use:** navigation isn't happening, a lifecycle hook isn't firing, the back button is
> broken, intents aren't arriving, or you suspect a page/component leak.

Use this as a diagnostic checklist. Work top-down.

## 1. "Navigation doesn't happen at all"

- **Did you await `GoToAsync`?** It returns `Task<bool>`. Fire-and-forget swallows exceptions.
- **Did a guard return `false`?** `GoToAsync` returns `false` when an `ILeavingGuard` vetoed the
  leave. Check the page you're leaving for `CanLeaveAsync`.
- **Route unreachable?** Throws `InvalidOperationException`. Common cause: the segment name in
  `Navigation.Absolute().Root<T>()` doesn't match the `ShellContent("...")` route, or `T` wasn't
  registered with `AddComponent<T>()` / `AddPage<...>()`.
- **Did you bypass the engine?** Raw `Shell.GoToAsync` skips lifecycle + intents + leak tracking.
  Always go through `INavigationService`.
- **Reentrancy?** A navigation fired from inside a lifecycle hook is queued behind the
  `SemaphoreSlim`. If it never proceeds, you may be navigating synchronously inside `OnAppearingAsync`
  on the same frame — dispatch it via `Application.Current.Dispatcher.Dispatch(...)`.

## 2. "Lifecycle hook isn't firing"

- **Is the interface on the right object?**
  - MauiReactor component (`AddComponent<T>`) → interface goes on the **component**.
  - Classic MAUI page (`AddPage<TModel, TPage>()`) → interface goes on the **page model**, not the page.
- **Right generic argument?** `IAppearingAsync(MyIntent)` only fires when the intent type **exactly**
  matches `TIntent`. A base/derived mismatch means it won't fire.
- **`NavigationIntentBehavior.Strict` set?** Then non-generic hooks are **skipped** when an intent
  is present. Switch to `Fallthrough` (default) or add the generic hook.
- **Hook signature correct?** Must return `ValueTask`. A `Task`-returning method with the same name
  won't satisfy the interface and silently won't be invoked.

## 3. "Intent isn't arriving / wrong value"

- **Did you attach it?** `.WithIntent(obj)` on the navigation builder. `INavigationInfo.Intent` is
  `null` otherwise.
- **Is the intent type the one the target expects?** The engine matches by the generic argument of
  `IAppearingAware<TIntent>` / `IEnteringAware<TIntent>`.
- **`AwaitableIntent<T>` result is `default`?** The resolving page either never called
  `SetResult`, or was popped without it. That's the contract — handle `default` as "user cancelled".
- **`await intent` hangs?** The awaiter only completes when the resolving page **leaves** the stack.
  Make sure the picker pops after `SetResult`.

## 4. "Back button doesn't work"

- The engine registers a back `ICommand` with the platform. It calls
  `Navigation.Relative().Pop()` and uses `FireAndForget(logger)` — so errors log but don't throw.
- If the page has an `ILeavingGuard`, back is subject to it. Use `NavigationBehavior.IgnoreGuards`
  for a forced back (e.g. after user confirmation).
- On the **root** of a section there's nothing to pop — that's expected, not a bug.

## 5. "Pages / components aren't being disposed (leak)"

- Confirm `NavigationLeakDetectorState`. `EnabledWithDebugger` only fires under the debugger;
  flip to `Enabled` to catch leaks in release-like runs:
  ```csharp
  .WithLeakDetectorState(NavigationLeakDetectorState.Enabled)
  ```
- Common leak sources:
  - Event handlers attached to **static** or long-lived objects (e.g. `Application.Current`) and
    never detached. Detach in `Dispose`/`OnLeavingAsync`.
  - Capturing the page in a `Timer`/long-running `Task` closure.
  - Holding the component via a singleton service. Components are **scoped** — don't promote them.
- The detector reports on disposal; a reported leak means the engine expected `Dispose` but it
  wasn't called within the detection window.

## 6. "Build/AOT warnings after my change"

- New **ILxxxx** trimming warnings ⇒ you added reflective code without `[DynamicallyAccessedMembers]`.
  See `engine-internals.md` (AOT section).
- **NU1507** ⇒ already suppressed repo-wide; don't reintroduce a real cause.
- Apple-platform compile items missing ⇒ the `ApplePlatform` MSBuild target in the `.csproj` controls
  inclusion of `Platforms/Apple/**`; don't move those files without updating it.

## 7. Quick diagnostic recipe

1. Enable logging: `INavigationService` honors `ILogger<NavigationService>` from DI. Add a console
   logger in the sample (`Microsoft.Extensions.Logging.Console` is already referenced).
2. Turn the leak detector to `Enabled`.
3. Reproduce, capture:
   - the `GoToAsync` return value (`true`/`false`),
   - any `InvalidOperationException` messages,
   - lifecycle-hook `Debug.WriteLine`s,
   - leak-detector output.
4. Cross-reference with the flow diagram in `engine-internals.md` to localize the stage that failed.

## Checklist after a fix

- [ ] Repro no longer reproduces; hook/intent/disposal now works.
- [ ] `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj` green.
- [ ] No new warnings (`dotnet build Nalu.Reactor.Navigation.slnx`).
- [ ] If you changed a public API, update XML docs and the relevant skill file under `ai/skills/`.
