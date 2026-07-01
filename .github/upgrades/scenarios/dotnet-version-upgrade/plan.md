# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade the Acme.App solution from .NET 8 to .NET 10 while preserving MAUI Windows 10 runtime compatibility.
**Scope**: 6 projects (WinForms, WPF, MAUI, class libraries, tests) with incompatible package and API findings concentrated in app heads.

## Tasks

### 01-prerequisites-and-baseline: Verify SDK/tooling and establish net10 baseline

Validate local/tooling prerequisites for net10.0, confirm global.json compatibility if present, and capture a clean baseline build/test state before code upgrades begin. This task sets the safety baseline for the rest of execution and confirms the working branch is ready for sequential upgrade commits.

This task also confirms that current MAUI Windows compatibility requirements are explicit before project edits begin, so later TFM updates retain `windows10.0.19041.0` compatibility.

**Done when**: .NET 10 SDK readiness is verified, baseline build/test status is captured, and upgrade prerequisites are documented in task artifacts.

---

### 02-enable-central-package-management: Introduce centralized package version management

Add central package management for the solution by introducing `Directory.Packages.props` and normalizing package version declarations across projects. This aligns with the approved package management option and reduces drift while package compatibility fixes are applied.

The task includes preserving existing package identities while centralizing only versions so project behavior does not change unexpectedly.

**Done when**: `Directory.Packages.props` exists, projects consume centralized versions, and the solution restores/builds successfully after CPM adoption.

---

### 03-upgrade-acme-app-winforms: Upgrade Acme.App to net10 with package/API compatibility fixes

Upgrade `src/Acme.App/Acme.App.csproj` and directly-related dependencies to net10.0, addressing incompatible packages and API/behavioral changes identified for the WinForms head. This isolates WinForms-specific risk from other app heads and keeps validation localized.

Changes include updating target framework declarations, adapting code for breaking API usage, and maintaining runtime behavior parity where practical.

**Done when**: Acme.App targets net10, restores/builds cleanly, and related tests/build validations pass without warnings in modified projects.

---

### 04-upgrade-acme-app-maui: Upgrade MAUI app to net10 targets while preserving Windows 10 compatibility

Upgrade `src/Acme.App.Maui/Acme.App.Maui.csproj` from net8 to net10 platform targets and fix MAUI/API compatibility issues found by assessment. This task must preserve Windows compatibility by keeping the Windows target pinned to a Windows 10-capable TFM (`net10.0-windows10.0.19041.0`).

The task includes validating Android/iOS/MacCatalyst target updates and ensuring MAUI package references remain consistent under CPM.

**Done when**: MAUI project targets net10 platform TFMs including `net10.0-windows10.0.19041.0`, the project restores/builds, and no warnings remain in modified MAUI-related projects.

---

### 05-upgrade-acme-app-wpf: Upgrade WPF app and resolve high-volume API/package incompatibilities

Upgrade `src/Acme.App.Wpf/Acme.App.Wpf.csproj` to net10 Windows and resolve the largest concentration of mandatory compatibility issues (binary/source API incompatibilities and package incompatibilities). This task is isolated because assessment indicates significantly higher risk and issue volume than other projects.

Work includes package replacement/removal decisions per approved options, inline API fixes, and validation of WPF behavior-affecting changes.

**Done when**: WPF project targets net10-windows, incompatible package/API issues are resolved per task scope, and the project builds warning-free.

---

### 06-upgrade-shared-libraries-and-tests: Upgrade shared libraries and test project to net10

Upgrade `src/Acme.Core`, `src/Acme.Infrastructure`, and `tests/Acme.Core.Tests` to net10 targets after application heads are migrated. This consolidates shared references, finalizes package compatibility alignment, and addresses deprecated/incompatible test package findings.

This task also ensures all project-to-project references remain valid and test projects run on the upgraded target framework.

**Done when**: Core, Infrastructure, and test projects target net10-compatible TFMs, restore/build succeeds, and test projects execute successfully.

---

### 07-final-validation-and-cleanup: Validate whole solution and close deferred compatibility work

Run final full-solution restore/build/test validation, close or explicitly track any deferred unsupported package resolution items, and verify no warnings remain in modified projects. Confirm the upgrade success criteria from the scenario, including compatibility and dependency consistency.

This task finalizes the scenario state and ensures artifacts reflect what changed and what (if anything) remains as documented follow-up.

**Done when**: Full solution build succeeds, tests pass, incompatibility/deferred items are resolved or documented, and upgrade artifacts are ready for completion.
