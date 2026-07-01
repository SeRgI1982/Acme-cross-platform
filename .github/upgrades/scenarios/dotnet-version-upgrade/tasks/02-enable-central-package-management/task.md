# 02-enable-central-package-management: Introduce centralized package version management

Add central package management for the solution by introducing `Directory.Packages.props` and normalizing package version declarations across projects. This aligns with the approved package management option and reduces drift while package compatibility fixes are applied.

The task includes preserving existing package identities while centralizing only versions so project behavior does not change unexpectedly.

## Research Findings

### Projects Affected
- `src/Acme.App/Acme.App.csproj`
- `src/Acme.App.Maui/Acme.App.Maui.csproj`
- `src/Acme.App.Wpf/Acme.App.Wpf.csproj`
- `src/Acme.Core/Acme.Core.csproj`
- `src/Acme.Infrastructure/Acme.Infrastructure.csproj`
- `tests/Acme.Core.Tests/Acme.Core.Tests.csproj`

### Files to Modify
- `Directory.Packages.props` — new central package version catalog with `ManagePackageVersionsCentrally=true`.
- Each project file above — remove per-project `Version` attributes from `<PackageReference>` so CPM becomes authoritative.

### Packages Centralized
- AutoMapper, BusyIndicators, CommunityToolkit.Diagnostics, CommunityToolkit.Mvvm
- coverlet.collector, Microsoft.Extensions.* (DI/Http/Logging)
- Microsoft.Maui.Controls, Microsoft.Maui.Controls.Compatibility
- Microsoft.NET.Test.Sdk, Microsoft.WindowsAppSDK, Microsoft.Windows.SDK.BuildTools
- Microsoft.Xaml.Behaviors.WinUI.Managed, Microsoft.Xaml.Behaviors.Wpf
- Moq, Newtonsoft.Json, xunit, xunit.runner.visualstudio

### Dependencies & Risks
- The solution-level restore/build remains blocked by pre-existing MAUI net8 workload support errors under .NET 10 SDK (`NETSDK1202`), unrelated to CPM structure.
- Project-level restores for non-MAUI projects are used to validate CPM adoption without introducing regressions.

### Decisions Made
- Keep package identities and versions unchanged during CPM conversion (mechanical centralization only).
- Validate CPM using per-project restores/builds for Core/Infrastructure/App/WPF/Tests while MAUI baseline blocker is handled in a later task.

**Done when**: `Directory.Packages.props` exists, projects consume centralized versions, and package restore/build validation confirms CPM is working for modified projects with no CPM-specific restore errors.
