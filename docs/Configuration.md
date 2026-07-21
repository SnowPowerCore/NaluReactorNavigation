# Configuration

All configuration happens inside the lambda you pass to `UseNaluNavigation`:

```csharp
builder.UseNaluNavigation(config => config
    .AddComponent<HomePage>()
    .AddPage<LoginModel, LoginPage>()
    .WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)
    .WithNavigationIntentBehavior(NavigationIntentBehavior.Strict));
```

## `NavigationConfigurator` API

| Method                                                    | Effect                                                                        |
|-----------------------------------------------------------|-------------------------------------------------------------------------------|
| `AddComponent<TComponent>()`                              | Register a MauiReactor component (see [Page Registration](Page-Registration)). |
| `AddPage<TPageModel, TPage>()`                            | Register a classic MAUI `ContentPage` + its model.                            |
| `WithLeakDetectorState(NavigationLeakDetectorState)`      | Enable / disable the leak detector.                                            |
| `WithNavigationIntentBehavior(NavigationIntentBehavior)`  | Controls whether non-generic hooks also fire when an intent is present.       |

## `NavigationLeakDetectorState`

| Value                      | When it reports leaks                                                        |
|----------------------------|------------------------------------------------------------------------------|
| `Disabled`                 | Never.                                                                       |
| `EnabledWithDebugger`      | Only when a debugger is attached (default for sample).                        |
| `Enabled`                  | Always (use in your own debug builds).                                       |

When the detector sees a page/component that wasn't disposed, it logs a warning through the
standard MAUI logging pipeline. See [Troubleshooting](Troubleshooting) for what to look for.

## `NavigationIntentBehavior`

Controls the interaction between generic and non-generic lifecycle hooks when an intent is present.

| Value         | Behavior                                                                              |
|---------------|---------------------------------------------------------------------------------------|
| `Fallthrough` | (default) If only the non-generic `IAppearingAware` exists, it still fires even when an intent was passed. |
| `Strict`      | When an intent is present, **only** the matching generic hook runs; non-generic is skipped. |

```csharp
.WithNavigationIntentBehavior(NavigationIntentBehavior.Strict)
```

See [Lifecycle Hooks](Lifecycle-Hooks) for the full hook reference.

## AOT & trimming

This library ships `IsAotCompatible=true`. To stay AOT-clean:

- **Don't** use reflection-based (de)serialization in your app code.
- If you reflect over `Type` usages you pass to the configurator, annotate them with
  `[DynamicallyAccessedMembers]` to satisfy the trim analyzer (see the source of
  `NavigationConfigurator.AddPage<...>()` for the established pattern).
- Avoid `System.Reflection.Emit` and other dynamic codegen.

See [Best Practices](Best-Practices) for the full list.
