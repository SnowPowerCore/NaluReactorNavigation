---
applyTo: '**/*.cs'
---

# C# conventions (Nalu.Reactor.Navigation)

Full detail: [`ai/rules/conventions.md`](../../ai/rules/conventions.md).

- **Nullable + ImplicitUsings on.** Don't add `using System;`. Annotate cleanly; minimize `!`.
- **AOT required** (`IsAotCompatible=true`). No reflection-driven (de)serialization. Annotate
  reflective `Type` usages with `[DynamicallyAccessedMembers]` — pattern:
  `src/NavigationConfigurator.cs` → `AddPage<...>()`. Resolve every ILxxxx trim warning.
- **XML-doc every public member** (`<summary>`, `<param>`, `<typeparam>`, `<returns>`, `<exception>`).
- Namespaces: `Nalu`, `Nalu.Interfaces`, `Nalu.NavigationInfo`, `Nalu.Extensions`, `Nalu.ShellInfo`,
  `Nalu.Internals`. Match the namespace of the file you're editing.
- Type aliases when MAUI + MauiReactor appear together:
  `using Component = MauiReactor.Component;`, `using Page = Microsoft.Maui.Controls.Page;`,
  `using Shell = Microsoft.Maui.Controls.Shell;`.
- Match local file style (block namespaces, `#pragma warning disable IDE0290` where present).
- **No new warnings.** `NU1507` is suppressed repo-wide; don't reintroduce.
