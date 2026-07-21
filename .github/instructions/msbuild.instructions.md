---
applyTo: '**/*.csproj,**/*.props,**/*.targets,**/*.slnx,**/*.sln'
---

# MSBuild / solution conventions (Nalu.Reactor.Navigation)

Full detail: [`ai/rules/build-and-test.md`](../../ai/rules/build-and-test.md).

- The library `src/Nalu.Reactor.Navigation.csproj` is **multi-targeted**:
  `net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst`, and conditionally
  `net9.0-windows10.0.19041.0` on Windows.
- **Central Package Management** is on. Don't add inline `<PackageVersion>` — edit
  `Directory.Packages.props`. Reference packages with `<PackageReference Include="..." />` (no version).
- `Nullable`, `ImplicitUsings`, `LangVersion=latest`, `IsAotCompatible=true` come from
  `Directory.Build.props` and the csproj. Don't duplicate them in child projects.
- **Don't move `Platforms/Apple/**`.** Apple-platform compile items are gated by the custom
  `ApplePlatform` MSBuild target in `src/*.csproj`. Relocating those files breaks iOS/MacCatalyst builds.
- The library exposes internals to `Nalu.Reactor.Navigation.Tests` and `DynamicProxyGenAssembly2`
  via `<AssemblyAttribute Include="System.Runtime.CompilerServices.InternalsVisibleTo">`.
- Build: `dotnet build Nalu.Reactor.Navigation.slnx`.
- Test project is pinned to `net9.0-windows10.0.19041.0` with `RuntimeIdentifier=win-x64`.
