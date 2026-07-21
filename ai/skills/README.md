# Skills Index — Nalu.Reactor.Navigation

On-demand guides. **Only read the body of a skill when the current task matches its `When to use`.**
Otherwise the header line is enough.

| Skill file                       | When to use                                                                                  |
|----------------------------------|----------------------------------------------------------------------------------------------|
| `add-page.md`                    | Adding a new MauiReactor page/component or classic MAUI page to the app/library sample.       |
| `add-navigation.md`              | Wiring navigation between pages: relative push/pop, absolute root navigation, tabs/flyouts.  |
| `implement-lifecycle.md`         | Implementing `IAppearingAware`, `IDisappearingAware`, `IEnteringAware`, `ILeavingAware`, `ILeavingGuard`. |
| `use-intents.md`                 | Passing data to a page via intents, or returning a result via `AwaitableIntent<T>`.          |
| `write-tests.md`                 | Writing or updating unit tests (xUnit v3 + NSubstitute + FluentAssertions).                  |
| `engine-internals.md`            | Modifying `NavigationService`, the Shell proxies, `PageNavigationContext`, or the leak detector. |
| `troubleshoot-navigation.md`     | Diagnosing navigation not happening, lifecycle hooks not firing, or page-dispose/leak issues. |

## Reading order for a feature task

1. `rules/project.md` + `rules/conventions.md` (always).
2. The skill(s) matching the task.
3. The relevant source files referenced inside the skill.
