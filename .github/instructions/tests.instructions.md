---
applyTo: 'tests/**/*.cs,tests/**/*.csproj'
---

# Test conventions (Nalu.Reactor.Navigation)

Full detail: [`ai/skills/write-tests.md`](../../ai/skills/write-tests.md).

- Stack: **xUnit v3** + **NSubstitute** + **FluentAssertions**. `GlobalUsings.cs` already imports all three.
- Do **not** introduce Moq — `NSubstitute.Analyzers.CSharp` enforces NSubstitute.
- Class name `<Subject>Tests`; method name descriptive PascalCase.
- Always pass `[Fact(DisplayName = "...")]` / `[Theory(DisplayName = "...")]` with a readable sentence.
- Assert with FluentAssertions: `.Should().Be<T>()`, `.Should().Throw<T>().WithMessage("*...*")`.
- The library's internals are visible to tests — you can construct `NavigationService`,
  `NavigationConfigurator`, and the `ShellInfo` proxies directly.
- For engine tests, subclass `NavigationTestBase` and build the shell hierarchy with the
  in-memory `TestShellItemProxy` / `TestShellSectionProxy` / `TestShellContentProxy`. Never reach
  for a real MAUI `Shell` in a unit test.
- Reuse `TestComponent` / `LifecycleComponent` from `tests/TestComponents.cs` for marker components.
- A global `DispatcherSetup` assembly fixture installs a stub `IDispatcherProvider` — don't suppress it.
- No `Thread.Sleep`; `await` the `Task`/`ValueTask` from `GoToAsync`.
- Run: `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj`.
