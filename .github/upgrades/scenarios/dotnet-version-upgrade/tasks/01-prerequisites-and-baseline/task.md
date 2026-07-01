# 01-prerequisites-and-baseline: Verify SDK/tooling and establish net10 baseline

Validate local/tooling prerequisites for net10.0, confirm global.json compatibility if present, and capture a clean baseline build/test state before code upgrades begin. This task sets the safety baseline for the rest of execution and confirms the working branch is ready for sequential upgrade commits.

This task also confirms that current MAUI Windows compatibility requirements are explicit before project edits begin, so later TFM updates retain `windows10.0.19041.0` compatibility.

## Research Findings

### Projects Affected
- `src/Acme.App.Maui/Acme.App.Maui.csproj` — baseline failures are currently concentrated here and block whole-solution build.
- `src/Acme.App/Acme.App.sln` — solution-level baseline build was captured from this entry point.
- `tests/Acme.Core.Tests/Acme.Core.Tests.csproj` — test discovery/run baseline was checked in current state.

### Environment & Tooling Validation
- .NET SDK validation for `net10.0`: **Compatible SDK found**.
- `global.json` validation: **No global.json found**, so there is no pinned SDK constraint blocking net10 upgrade.
- Scenario preference already captures MAUI Windows compatibility requirement (`*-windows10.0.19041.0`).

### Baseline Build Status (captured before upgrade changes)
- Full workspace build currently **fails**.
- Dominant blockers are in MAUI project with Error/Build window evidence:
  - `NETSDK1202` for out-of-support workloads (`net8.0-android`, `net8.0-ios`, `net8.0-maccatalyst`)
  - `NETSDK1135` platform version mismatch (`SupportedOSPlatformVersion` higher than inferred `TargetPlatformVersion`)
  - Android/Windows MAUI compile failures (`CS0246`, `CS0103`, `CS0616`) due to unresolved platform namespaces/types under current configuration

### Baseline Test Status
- Test run triggered for `Acme.Core.Tests`: **0 tests discovered/executed** in current IDE run context.
- This is recorded as current baseline behavior prior to upgrade task execution.

### Decisions Made
- Do not fix build failures in this prerequisites task; use this as baseline evidence for app-specific upgrade tasks.
- Prioritize MAUI app upgrade task early in execution because it is the current global build blocker.

**Done when**: .NET 10 SDK readiness is verified, baseline build/test status is captured, and upgrade prerequisites are documented in task artifacts.
