# Skill: Engine internals

> **When to use:** the task modifies `src/Internals/NavigationService.cs`, the `ShellInfo` proxies,
> `PageNavigationContext`, `ShellRouteFactory`, the leak detector, or anything that changes **how**
> navigation is executed (not just *what* a page navigates to).

> This is a deep-dive skill. Reach for it only when the public-API skills don't cover the change.

## High-level flow

```
INavigationService.GoToAsync(INavigationInfo)
   │
   ├─ acquire _semaphore (serialize all navigations; reentrancy tracked via AsyncLocal<StrongBox<bool>>)
   ├─ resolve current shell state via IShellProxy (Section/Content/stack)
   ├─ consult ILeavingGuard.CanLeaveAsync on the page being left (unless NavigationBehavior.IgnoreGuards)
   ├─ build the Shell route string from INavigationInfo segments
   │     └─ NavigationSegmentAttribute.GetSegmentName(type)  (cached per type)
   ├─ shellProxy.GoToAsync(route, callback)        ← real Shell.GoToAsync under the hood
   ├─ resolve the target page/component from the scoped INavigationServiceProvider
   ├─ deliver intent + run lifecycle hooks (Entering → Appearing; Leaving/Disappearing on the old page)
   ├─ AwaitableIntent: when a resolving page leaves, call IAwaitableIntentController.Complete()
   └─ release _semaphore; return true/false (false ⇒ a guard blocked the leave)
```

## Concurrency model

- A single `SemaphoreSlim(1,1)` (`_semaphore`) serializes every `GoToAsync`.
- An `AsyncLocal<StrongBox<bool>> _isNavigating` detects **reentrant** navigation requests issued
  *from within* a lifecycle hook. Handle these carefully: they're queued, not dropped, but the engine
  must not deadlock on its own semaphore.
- `FireAndForget(logger)` is used for the back-button command path — make sure errors are logged.

## Time & dispatching

- `_timeProvider` is resolved from DI (`TimeProvider.System` by default); tests inject a fake.
  **Never** call `DateTime.UtcNow` / `Task.Delay` directly in the engine — go through `_timeProvider`.
- The 60 ms "touch debounce" (skipped with `NavigationBehavior.Immediate`) uses `_timeProvider`.
- UI dispatching happens through `Application.Current.Dispatcher`; tests stub the dispatcher via the
  assembly-level `TestDispatcherProvider`.

## The Shell proxy layer (`src/ShellInfo/`)

The engine never touches `Microsoft.Maui.Controls.Shell` directly. Instead it goes through:

| Interface             | Wraps                          | Key members                                              |
|-----------------------|--------------------------------|----------------------------------------------------------|
| `IShellProxy`         | the `Shell`                    | `Items`, `CurrentItem`, `GetContent`, `GoToAsync`, `InitializeWithContent` |
| `IShellItemProxy`     | `ShellItem` (flyout root)      | `Sections`, `CurrentSection`, `SegmentName`              |
| `IShellSectionProxy`  | `ShellSection` (tab)           | `Contents`, `CurrentContent`, `GetNavigationStack`, `RemoveStackPages` |
| `IShellContentProxy`  | `ShellContent` (root page)     | `SegmentName`, `Page`, `GetOrCreateContent`             |
| `IShellNavigationCallback` | navigation completion callback | `Success` / `Failure` / `Canceled`                  |

`ShellProxy` sets itself as the navigation service target via `SetNavigationService(this)` during
`InitializeAsync` so external (platform-initiated) back gestures route back through the engine.

### When you change the proxies

- Keep the interface contract intact — `NavigationTestBase` re-implements these proxies in-memory
  for tests; breaking the interface breaks the whole test suite.
- If you add a member to an `IShell*Proxy` interface, also implement it in both the real proxy
  (`ShellItemProxy`, etc.) **and** the test proxies (`TestShellItemProxy`, etc. in
  `NavigationTestBase.cs`).

## Page navigation context

`PageNavigationContext` (internal) attaches a small state object to each `Page` via
`BindableProperty` so the engine can recover the **segment name** and the bound page/component when
it walks the navigation stack. Use it when you need to associate engine state with a MAUI page:

```csharp
if (PageNavigationContext.HasNavigationContext(page))
{
    var ctx = PageNavigationContext.Get(page);
    ctx.SegmentName = ...;
}
```

`NavigationStackPage` is the read model returned by `IShellSectionProxy.GetNavigationStack()`.

## Leak detector

`LeakDetector` (internal, in `src/Internals/`) tracks pages/components that should be disposed.
Behavior is controlled by `INavigationConfiguration.LeakDetectorState`:

| Value                       | When it tracks                                  |
|-----------------------------|-------------------------------------------------|
| `Disabled`                  | Never.                                          |
| `EnabledWithDebugger` (default) | Only when `Debugger.IsAttached`.            |
| `Enabled`                   | Always.                                         |

The detector is constructed (or not) in `NavigationService`'s constructor and disposed with the
service. If you add new disposal paths, make sure they're observable by the detector.

## Route building

`ShellRouteFactory` / `TypeRouteFactory` (internal) translate an `INavigationInfo` into the route
string passed to `Shell.GoToAsync`. Segment names come from `NavigationSegmentAttribute` (or the
class name by default). When changing route logic:

- Keep `[NavigationSegment("name")]` honored (it overrides the type name).
- Remember generic types are flattened to `Name-Arg1-Arg2` by `GetTypeName`.

## AOT constraints to keep in mind

`IsAotCompatible=true`. When editing engine code:

- No `System.Text.Json` reflection-based (de)serialization of arbitrary types.
- All `Type`-driven reflection must carry `[DynamicallyAccessedMembers]`. The configurator already
  annotates page-model members (`PublicConstructors | PublicMethods | NonPublicMethods`) because
  lifecycle hooks are discovered reflectively.
- Don't use `Expression.Compile` / dynamic delegates.

## Testing engine changes

Use `NavigationTestBase` (see `write-tests.md`). For new internal behaviors:

1. Build the minimal shell hierarchy with the `Test*Proxy` classes.
2. Drive `NavigationService.GoToAsync(...)` with the relevant `NavigationInfo`.
3. Assert on proxy state and (if relevant) that lifecycle hooks were invoked (NSubstitute
   `Received()` on a substitute component/interface).

## Checklist before merging engine changes

- [ ] No direct `Shell.*` calls — everything goes through `IShellProxy`.
- [ ] No raw `DateTime`/`Task.Delay` — used `_timeProvider`.
- [ ] `[DynamicallyAccessedMembers]` preserved/added on new reflective `Type` usages.
- [ ] New `IShell*Proxy` members implemented in **both** real and test proxies.
- [ ] `dotnet build src/Nalu.Reactor.Navigation.csproj` is warning-clean (no new ILxxxx).
- [ ] `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj` is green.
