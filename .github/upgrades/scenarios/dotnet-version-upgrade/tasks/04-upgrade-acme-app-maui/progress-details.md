## Files Modified
- src/Acme.App.Maui/Acme.App.Maui.csproj
- src/Acme.App.Maui/App.xaml.cs
- src/Acme.App.Maui/Utils/Dialog.cs
- .github/upgrades/scenarios/dotnet-version-upgrade/tasks/04-upgrade-acme-app-maui/task.md

## Build Result
- `dotnet build src/Acme.App.Maui/Acme.App.Maui.csproj -p:Platform=x64`: succeeded.
- `run_build` (full workspace): succeeded after MAUI changes.
- MAUI-related warnings in modified files were resolved (removed obsolete MainPage/DisplayAlert usage).

## Test Result
- `dotnet test tests/Acme.Core.Tests/Acme.Core.Tests.csproj`: passed (1/1).

## Changes Summary
- Upgraded MAUI project target to `net10.0-windows10.0.19041.0` to keep Windows 10 compatibility and remove current net8 workload EOL blockers.
- Updated MAUI app startup from obsolete `MainPage` assignment to `CreateWindow` override.
- Updated dialog helper from obsolete `MainPage.DisplayAlert` to `Windows[0].Page.DisplayAlertAsync` pattern.

## Issues Encountered
- Initial MAUI build produced obsolete API warnings in `App.xaml.cs` and `Utils/Dialog.cs`; resolved inline within this task.
