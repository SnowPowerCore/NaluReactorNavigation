---
applyTo: 'src/Internals/**/*.cs,src/ShellInfo/**/*.cs,src/NavigationInfo/**/*.cs,src/NavigationService.cs,src/NavigationConfigurator.cs,src/NavigationHost.cs,src/NavigationBehavior.cs,src/IAwaitableIntentController.cs'
---

# Navigation engine internals (Nalu.Reactor.Navigation)

You're editing the engine. Read [`ai/skills/engine-internals.md`](../../ai/skills/engine-internals.md)
before non-trivial changes.

- All navigation goes through `INavigationService.GoToAsync(INavigationInfo)`. The engine serializes
  calls with a `SemaphoreSlim(1,1)` and tracks reentrancy via `AsyncLocal<StrongBox<bool>>`.
- **Never touch `Microsoft.Maui.Controls.Shell` directly.** Go through the `IShellProxy` /
  `IShellItemProxy` / `IShellSectionProxy` / `IShellContentProxy` interfaces in `src/ShellInfo/`.
- If you add a member to an `IShell*Proxy` interface, implement it in **both** the real proxy
  (`ShellItemProxy`, …) **and** the test proxies (`TestShellItemProxy`, … in
  `tests/NavigationTestBase.cs`). Breaking the contract breaks the whole suite.
- **No `DateTime.UtcNow` / `Task.Delay`** — use the injected `TimeProvider` (`_timeProvider`).
- **AOT**: every reflective `Type` usage needs `[DynamicallyAccessedMembers]`. The configurator uses
  `PublicConstructors | PublicMethods | NonPublicMethods` for page models because lifecycle hooks are
  discovered reflectively. Don't add `System.Text.Json` reflection (de)serialization or `Expression.Compile`.
- `PageNavigationContext` (internal) attaches engine state to a `Page` via `BindableProperty`.
  `NavigationStackPage` is the read model returned by `IShellSectionProxy.GetNavigationStack()`.
- `LeakDetector` is constructed (or not) based on `INavigationConfiguration.LeakDetectorState`
  (`Disabled` / `EnabledWithDebugger` / `Enabled`); disposed with the `NavigationService`.
- Route strings are built by `ShellRouteFactory` / `TypeRouteFactory`. Segment names come from
  `NavigationSegmentAttribute` (or type name); generics flatten to `Name-Arg1-Arg2`.
- Must stay warning-clean: `dotnet build src/Nalu.Reactor.Navigation.csproj` (no new ILxxxx).
