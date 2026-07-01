## Files Modified
- src/Acme.Core/Acme.Core.csproj
- src/Acme.Infrastructure/Acme.Infrastructure.csproj
- tests/Acme.Core.Tests/Acme.Core.Tests.csproj
- tests/Acme.Core.Tests/packages.lock.json
- src/Acme.Core/Services/VideoService.cs
- src/Acme.Core/ViewModels/ShellViewModel.cs
- .github/upgrades/scenarios/dotnet-version-upgrade/tasks/06-upgrade-shared-libraries-and-tests/task.md

## Build Result
- `run_build` (workspace): succeeded.
- Shared libraries now build on `net10.0`.
- Test project now builds on `net10.0-windows10.0.26100.0`.
- Fixed CA2017 logging warnings in Core files touched by this task.

## Test Result
- `dotnet test tests/Acme.Core.Tests/Acme.Core.Tests.csproj`: passed (1/1) on .NET 10 target.

## Changes Summary
- Upgraded `Acme.Core` and `Acme.Infrastructure` target frameworks from `net8.0` to `net10.0`.
- Upgraded `Acme.Core.Tests` target framework from `net8.0-windows10.0.26100.0` to `net10.0-windows10.0.26100.0`.
- Kept package management CPM-based with no per-project version overrides.
- Corrected logger overload usage in Core to remove CA2017 warnings within this task scope.

## Issues Encountered
- None blocking. Migration and test execution succeeded after TFM updates and warning fixes.
