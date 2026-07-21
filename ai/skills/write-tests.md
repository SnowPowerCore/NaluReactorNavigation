# Skill: Write tests

> **When to use:** the task is "add a test", "cover this scenario", "fix a failing test", or you're
> modifying code under `tests/`.

## Stack

- **xUnit v3** (`xunit.v3`) — `[Fact]`, `[Theory]`, `[InlineData]`, assembly fixtures.
- **NSubstitute** for mocks (the assembly is exposed to `DynamicProxyGenAssembly2` so NSubstitute
  can proxy internal types too).
- **FluentAssertions** for assertions.

`GlobalUsings.cs` already imports the big three:

```csharp
global using FluentAssertions;
global using NSubstitute;
global using Xunit;
```

So test files typically only need `using Nalu;` / `using Nalu.Interfaces;` etc.

## Project facts

- Tests target **`net9.0-windows10.0.19041.0`** with `RuntimeIdentifier=win-x64`.
- Run: `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj`.
- Internals are visible: you can construct `NavigationService`, `NavigationConfigurator`, and the
  `ShellInfo` proxies directly.
- A global `DispatcherSetup` assembly fixture installs a stub `IDispatcherProvider` (`TestDispatcher`)
  so MAUI dispatcher calls don't fail in tests.

## Test style (match the existing files)

### Naming

- Class name: `<Subject>Tests` (`NavigationConfiguratorTests`, `NavigationServiceLifecycleTests`).
- Method name: descriptive **PascalCase**, no underscores.
- Always pass `[Fact(DisplayName = "...")]` / `[Theory(DisplayName = "...")]` with a human-readable
  sentence — this is what shows in the test explorer.

```csharp
[Fact(DisplayName = "AddComponent<T> maps the component type to itself")]
public void AddComponentMapsComponentTypeToItself() { ... }
```

### Arrange / Act / Assert with FluentAssertions

```csharp
var services = new ServiceCollection();
var config = new NavigationConfigurator(services, typeof(MyTests));

config.AddComponent<TestComponent>();

config.Mapping[typeof(TestComponent)].Should().Be<TestComponent>();
```

### Asserting exceptions

```csharp
Action act = () => config.AddComponent(typeof(string));

act.Should().Throw<ArgumentException>()
   .WithMessage("*must be a MauiReactor Component*");
```

(`WithMessage` accepts `*` wildcards.)

### Mocking with NSubstitute

```csharp
var shell = Substitute.For<IShellProxy>();
shell.GetContent("home").Returns(contentProxy);

await navigationService.GoToAsync(Navigation.Absolute().Root<HomePage>());

shell.Received().GoToAsync(Arg.Is<string>(r => r.Contains("home")), Arg.Any<object>());
```

For internal interfaces (`INavigationServiceProviderInternal`, `IShellProxy` section proxies),
substitute them directly — they're visible to the test assembly.

## Engine tests: use `NavigationTestBase`

Tests that exercise the navigation engine derive from `NavigationTestBase`
(`tests/NavigationTestBase.cs`). It provides:

- An in-memory shell hierarchy made of `TestShellItemProxy`, `TestShellSectionProxy`,
  `TestShellContentProxy` implementing the `IShell*Proxy` interfaces — no real MAUI Shell required.
- A wired `NavigationService`, `INavigationConfiguration`, and `IServiceProvider`.
- `ServiceLocator` (`AsyncLocal<IServiceProvider>`) for scope resolution.

When writing an engine test:

1. Subclass `NavigationTestBase`.
2. In the constructor or a setup method, build the shell hierarchy you need using the internal
   `Test*Proxy` classes.
3. Call `NavigationService.GoToAsync(...)` and assert on the resulting proxy state (e.g.
   `ShellProxy.CurrentSection.CurrentContent`).

See `NavigationServiceLifecycleTests.cs` for full examples.

## Reusable test components

`tests/TestComponents.cs` defines lightweight `Component` subclasses (`TestComponent`,
`LifecycleComponent`) and helpers used across tests. Reuse them instead of inventing new ones
when you just need a marker component.

## Things to avoid

- ❌ Don't reach for a real MAUI `Shell` — that needs a windowed host. Always go through the proxies.
- ❌ Don't use `Thread.Sleep` to wait for async work. `await` the `Task`/`ValueTask` returned by
  `GoToAsync`, or use `FluentAssertions` `Execution.Time(...)` for timing-sensitive cases.
- ❌ Don't suppress the global `TestDispatcherProvider` — engine code dispatches onto it.
- ❌ Don't introduce Moq — the repo standardized on NSubstitute (an analyzer enforces it).

## Checklist

- [ ] File under `tests/`, namespace `NaluReactorNav.Tests`.
- [ ] `[Fact(DisplayName = "...")]` with a readable sentence.
- [ ] FluentAssertions for asserts; `WithMessage("...")` for exception messages.
- [ ] NSubstitute for mocks; reuse `Test*Proxy` / `TestComponent` where possible.
- [ ] `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj` is green.
