## Files Modified
- Directory.Packages.props
- src/Acme.App/Acme.App.csproj
- src/Acme.App.Maui/Acme.App.Maui.csproj
- src/Acme.App.Wpf/Acme.App.Wpf.csproj
- src/Acme.Core/Acme.Core.csproj
- src/Acme.Infrastructure/Acme.Infrastructure.csproj
- tests/Acme.Core.Tests/Acme.Core.Tests.csproj
- tests/Acme.Core.Tests/packages.lock.json
- .github/upgrades/scenarios/dotnet-version-upgrade/tasks/02-enable-central-package-management/task.md

## Build Result
- Solution restore/build: still blocked by pre-existing MAUI net8 workload support errors under .NET 10 SDK (NETSDK1202) captured in baseline.
- CPM validation restores/builds succeeded for:
  - src/Acme.Core/Acme.Core.csproj
  - src/Acme.Infrastructure/Acme.Infrastructure.csproj
  - src/Acme.App/Acme.App.csproj
  - src/Acme.App.Wpf/Acme.App.Wpf.csproj
  - tests/Acme.Core.Tests/Acme.Core.Tests.csproj
- CPM-specific errors/warnings: none observed.

## Test Result
- Not re-run in this task (task scope is package metadata centralization and restore/build validation).

## Changes Summary
- Introduced `Directory.Packages.props` with centralized `PackageVersion` entries.
- Removed per-project `Version` attributes from all `PackageReference` items across solution projects.
- Kept package identities and effective versions unchanged (mechanical CPM migration only).
- Updated task artifact with research findings and validation rationale.

## Issues Encountered
- Full solution restore remains blocked by MAUI net8 workload EOL errors in .NET 10 SDK; this blocker predates CPM conversion and is addressed in later MAUI upgrade task.
