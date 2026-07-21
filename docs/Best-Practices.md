# Best Practices

A concise checklist of habits that keep your Nalu.Reactor.Navigation app healthy, fast, and AOT-clean.

## Dependency injection

- ✅ **Inject, don't service-locate.** Pages/components are scoped — let DI build them.
- ✅ Inject `INavigationService` wherever you need to navigate.
- ✅ For result-returning flows, inject `INavigationService` and call
  `ResolveIntentAsync<TPage, TResult>` — don't reach for a static.
- ❌ Don't resolve the engine or pages via `ServiceProvider.GetService(...)` in render code.

## Navigation

- ✅ Always go through `INavigationService.GoToAsync(INavigationInfo)`.
- ✅ Pick `Relative` vs `Absolute` deliberately:
  - `Relative` mutates the **current** section's stack.
  - `Absolute` switches `ShellItem`/`ShellSection`/root and can push on top.
- ✅ Use `Root<TPage>()` for absolute roots — `ShellContent<TPage>()` is obsolete.
- ✅ `await` every `GoToAsync` call — the `Task<bool>` result tells you if a guard blocked the leave.
- ❌ Never call `Shell.GoToAsync("…")` directly. You'll lose intents, lifecycle, and leak tracking.

## Passing data

- ✅ Pass page data via `.WithIntent(...)`.
- ✅ Return data via `AwaitableIntent<T>` + `ResolveIntentAsync<TPage, TResult>`.
- ❌ Don't use constructor arguments, static state, or Shell query strings for app data.

## Lifecycle hooks

- ✅ Implement only the interfaces you need; the engine no-ops the rest.
- ✅ Return `ValueTask.CompletedTask` for synchronous work (no allocation).
- ✅ Use `ILeavingGuard` for "are you sure?" prompts; return `false` to cancel.
- ❌ Don't perform navigation inside `OnAppearingAsync` unless you must (engine semaphore reentrance).
- ❌ Don't block on `.Result` / `.Wait()` — hooks are `async`.
- ❌ Don't do must-always-run cleanup in `OnLeavingAsync`; implement `IDisposable`.

## Page registration

- ✅ Register **every** routed page/component via `AddComponent<T>()` or `AddPage<TModel, TPage>()`.
- ✅ Tag root `ShellContent`s with `Navigation.PageTypeProperty`.
- ✅ Keep `ShellContent("…")` route segments unique across the Shell.
- ❌ Don't `new` your routed component inside `ShellContent`.

## AOT & trimming

The library is `IsAotCompatible=true`. To stay clean:

- ✅ Avoid reflection-based (de)serialization (use `System.Text.Json` source generators, MessagePack, etc.).
- ✅ Annotate reflective `Type` usages with `[DynamicallyAccessedMembers]`.
- ❌ Don't use `System.Reflection.Emit` or other dynamic codegen.
- ❌ Don't feed the configurator types whose members are trimmed away at runtime.

## Leak detection

- ✅ Enable the leak detector in `Debug` builds:

  ```csharp
  .WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)
  ```

- ✅ Implement `IDisposable` on components that own disposable resources; the engine disposes scoped
  pages/components when they leave.
- ✅ Investigate every leak warning — they almost always point to a missing `Dispose` or an event
  handler that wasn't unsubscribed.

See [Troubleshooting](Troubleshooting) for the leak warning text and fixes.

## Concurrency

- ✅ The engine serializes navigation through an internal semaphore, so concurrent `GoToAsync`
  calls are queued — but you should still `await` each one before issuing the next.
- ✅ Offload long-running work to a service; don't do it inline in `OnAppearingAsync`.
- ❌ Don't fire-and-forget `GoToAsync` (`_ = _navigation.GoToAsync(...)`) unless you genuinely don't
  care about the result.

## Testing

- ✅ Mock `INavigationService` with NSubstitute (`Substitute.For<INavigationService>()`).
- ✅ Assert on the `INavigationInfo` you pass to `GoToAsync`, not on Shell state.
- ✅ For `AwaitableIntent<T>` flows, call `SetResult` from the test and `await` the intent directly.
- ❌ Don't assert on Shell route strings — they're an engine implementation detail.

See the `tests/` project for examples: `NavigationBuilderTests.cs`,
`NavigationServiceLifecycleTests.cs`, `PageNavigationContextTests.cs`.
