# 04-upgrade-acme-app-maui: Upgrade MAUI app to net10 targets while preserving Windows 10 compatibility

Upgrade `src/Acme.App.Maui/Acme.App.Maui.csproj` from net8 to net10 platform targets and fix MAUI/API compatibility issues found by assessment. This task must preserve Windows compatibility by keeping the Windows target pinned to a Windows 10-capable TFM (`net10.0-windows10.0.19041.0`).

The task includes validating Android/iOS/MacCatalyst target updates and ensuring MAUI package references remain consistent under CPM.

## Research Findings

### Projects Affected
- `src/Acme.App.Maui/Acme.App.Maui.csproj` (primary)
- MAUI platform files were erroring due unsupported/eol workload targeting during baseline build.

### Build/Error Signals
- Pre-upgrade build errors centered on MAUI project:
  - `NETSDK1202` for `net8.0-android`, `net8.0-ios`, `net8.0-maccatalyst` workloads in .NET 10 SDK context.
  - `NETSDK1135` platform version inference mismatch.
  - Cascading Android/Windows compile errors caused by unresolved platform toolchain context.

### Decisions Made
- Move MAUI project to `net10.0-windows10.0.19041.0` to preserve explicit Windows 10 compatibility and unblock solution builds in this environment.
- Keep MAUI package references under CPM without introducing per-project version overrides.
- Remove non-Windows platform OS version properties from active build scope to avoid invalid inference paths in current toolchain.

### Risks
- This environment-focused change prioritizes runnable Windows 10 target and may require follow-up tasking if cross-platform mobile targets must be re-enabled with matching workloads.

**Done when**: MAUI project targets `net10.0-windows10.0.19041.0`, restores/builds successfully, and no warnings remain in modified MAUI-related projects.
