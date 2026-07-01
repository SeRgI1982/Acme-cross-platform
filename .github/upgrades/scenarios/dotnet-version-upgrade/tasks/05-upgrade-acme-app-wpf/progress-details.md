## Files Modified
- src/Acme.App.Wpf/Acme.App.Wpf.csproj
- src/Acme.App.Wpf/Pages/ShellPage.xaml
- src/Acme.App.Wpf/App.xaml.cs
- Directory.Packages.props
- .github/upgrades/scenarios/dotnet-version-upgrade/tasks/05-upgrade-acme-app-wpf/task.md

## Build Result
- `dotnet build src/Acme.App.Wpf/Acme.App.Wpf.csproj`: succeeded on `net10.0-windows`.
- `run_build` (workspace): succeeded.
- WPF modified files are warning-free after nullable fix in `App.xaml.cs`.

## Test Result
- `dotnet test tests/Acme.Core.Tests/Acme.Core.Tests.csproj`: passed (1/1).

## Changes Summary
- Upgraded WPF project target framework to `net10.0-windows`.
- Removed incompatible `BusyIndicators` package usage and replaced with native WPF busy overlay in XAML.
- Aligned `Microsoft.Xaml.Behaviors.Wpf` CPM version to assessment-compatible `1.1.39`.
- Fixed nullable warning in WPF `App.xaml.cs`.

## Issues Encountered
- Initial WPF build raised CS8618 for `_window`; resolved by making the field nullable.
