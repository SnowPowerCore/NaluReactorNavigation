# Tabs & Flyout

Nalu.Reactor.Navigation uses MAUI Shell's hierarchy for multi-section apps. The library intercepts
section switching through `NavigationHost` and `Navigation.Absolute().Root<T>()`, so tabs and
flyout items work the same way as a single-section app: lifecycle hooks, intents, and leak detection
all keep firing.

## Shell hierarchy cheat-sheet

```
Shell
└── FlyoutItem            ← top-level drawer item (or TabBar for a tab strip)
    └── ShellSection      ← a tab
        └── ShellContent  ← the root content of a section (your page)
            └── (navigation stack of pushed pages)
```

- **`FlyoutItem`** — a drawer entry. Use when you want a hamburger menu.
- **`TabBar`** — bottom tab strip (no drawer).
- **`ShellSection`** — a single tab inside a `FlyoutItem` or `TabBar`.
- **`ShellContent`** — the root content of a section; backed by one of your components via
  `Navigation.PageTypeProperty`.

## Declaring the hierarchy

In `App.cs`:

```csharp
using MauiReactor;
using Nalu.NavigationInfo;

public partial class App : Component
{
    public override VisualNode Render() =>
        new NavigationHost(() =>
            Shell(
                FlyoutItem("Home",
                    ShellContent("Home")
                        .Set(Navigation.PageTypeProperty, typeof(HomePage))
                ),
                FlyoutItem("Second Tab",
                    ShellContent("SecondTab")
                        .Set(Navigation.PageTypeProperty, typeof(TabTwoPage))
                ),
                FlyoutItem("Settings",
                    ShellContent("Settings")
                        .Set(Navigation.PageTypeProperty, typeof(SettingsPage))
                )
            )
        );
}
```

> The string passed to `ShellContent("…")` is the **route segment** used by absolute navigation.
> It must be unique across the Shell.

For a **bottom tab bar** (no flyout), replace `FlyoutItem` with `TabBar`:

```csharp
Shell(
    TabBar(
        ShellContent("Home").Set(Navigation.PageTypeProperty, typeof(HomePage)),
        ShellContent("Search").Set(Navigation.PageTypeProperty, typeof(SearchPage))
    )
)
```

You can also nest `ShellSection`s inside a single `FlyoutItem` to get a drawer entry that itself
has tabs:

```csharp
FlyoutItem("Dashboard",
    ShellSection("Overview",
        ShellContent("Overview").Set(Navigation.PageTypeProperty, typeof(OverviewPage))
    ),
    ShellSection("Charts",
        ShellContent("Charts").Set(Navigation.PageTypeProperty, typeof(ChartsPage))
    )
)
```

## Switching sections (absolute navigation)

To programmatically switch tabs or flyout items, use **absolute** navigation:

```csharp
// Switch to the Settings flyout item
await _navigation.GoToAsync(Navigation.Absolute().Root<SettingsPage>());

// Switch to a tab whose ShellContent uses a custom route
await _navigation.GoToAsync(Navigation.Absolute().Root<TabTwoPage>());

// Switch to a root AND push a detail page on top, in one trip
await _navigation.GoToAsync(
    Navigation.Absolute().Root<HomePage>().Add<DetailPage>());
```

When you switch `ShellItem` or `ShellSection`, the default behavior flags clear the outgoing
section's nav stack (see `PopAllPagesOnItemChange` / `PopAllPagesOnSectionChange` in
[Navigation](Navigation#behavior-flags)).

## Pushing inside a section

Once you're on a section, push pages the same way as in a single-section app:

```csharp
await _navigation.GoToAsync(
    Navigation.Relative().Push<DetailPage>().WithIntent(new DetailPageProps { Id = 7 }));
```

The pushed page lives on the **current** section's stack; switching sections will pop it (subject to
`ILeavingGuard`).

## Lifecycle on section switches

- **Leaving the current section** → `IDisappearingAware` and `ILeavingAware` fire on the outgoing
  page; an `ILeavingGuard` may cancel the switch by returning `false`.
- **Entering the new section** → `IEnteringAware` and `IAppearingAware` fire on the incoming root.

See [Lifecycle Hooks](Lifecycle-Hooks) for the full reference.

## Checklist

- [ ] Every root `ShellContent` is tagged with `Navigation.PageTypeProperty`.
- [ ] Route segments (`ShellContent("…")`) are unique across the whole Shell.
- [ ] Used `Navigation.Absolute().Root<T>()` to switch sections programmatically.
- [ ] Pushed pages (non-roots) have no `ShellContent` entry.
