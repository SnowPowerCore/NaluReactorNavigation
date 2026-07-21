# Build & Test — Nalu.Reactor.Navigation

## Prerequisites

- **.NET 9 SDK** with the MAUI workload (`dotnet workload install maui`).
- On Windows: Windows SDK for `net9.0-windows10.0.19041.0`.
- On macOS: Xcode for iOS/Mac Catalyst builds.

> The solution uses `.slnx` (XML solution format). `dotnet build`/`dotnet test` accept it directly.

## Build the whole solution

```powershell
dotnet build Nalu.Reactor.Navigation.slnx
```

Build only the library:

```powershell
dotnet build src/Nalu.Reactor.Navigation.csproj
```

> The library is multi-targeted. Building `src/...csproj` compiles **all** configured TFMs
> (`net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst`, and `net9.0-windows10.0.19041.0` on Windows).

## Run the tests

The tests project targets `net9.0-windows10.0.19041.0` with `RuntimeIdentifier=win-x64`.
Run from the repo root:

```powershell
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj
```

Or run a specific test class / method:

```powershell
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj --filter "FullyQualifiedName~NavigationConfiguratorTests"
dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj --filter "FullyQualifiedName~NavigationConfiguratorTests.AddComponentMapsComponentTypeToItself"
```

The tests use **xUnit v3**; trait/category filtering works with `--filter "TraitName=Value"`.

## Run the sample app

```powershell
dotnet build sample/Nalu.Reactor.Navigation.Sample.csproj -t:Run -f net9.0-windows10.0.19041.0
# or, from VS Code, use the MAUI extension's debug launcher for Windows/Android/iOS.
```

The sample targets the same platforms as the library; pick the framework with `-f`.

## Workflows to run before declaring work done

1. `dotnet build Nalu.Reactor.Navigation.slnx` — must succeed with **zero** warnings you introduced.
2. `dotnet test tests/Nalu.Reactor.Navigation.Tests.csproj` — must be **green**.
3. If you touched `Directory.Packages.props`, restore and rebuild; CPM means versions are centralized.

## Common build pitfalls

- **`NU1507`** — already suppressed at the repo level; don't reintroduce.
- **AOT warnings (ILxxxx)** — must be resolved. See `conventions.md` (AOT section).
- **Apple platform items** — handled by the custom `ApplePlatform` MSBuild target in the `.csproj`;
  don't move `Platforms/Apple/**` files without updating it.
- **Windows TFM only on Windows** — `net9.0-windows10.0.19041.0` is conditionally included; on
  macOS/Linux builds the library targets the other three TFMs only.
