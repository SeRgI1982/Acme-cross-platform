# 03-upgrade-acme-app-winforms: Upgrade Acme.App to net10 with package/API compatibility fixes

Upgrade `src/Acme.App/Acme.App.csproj` and directly-related dependencies to net10.0, addressing incompatible packages and API/behavioral changes identified for the WinForms head. This isolates WinForms-specific risk from other app heads and keeps validation localized.

Changes include updating target framework declarations, adapting code for breaking API usage, and maintaining runtime behavior parity where practical.

## Research Findings

### Projects Affected
- `src/Acme.App/Acme.App.csproj` (primary scope)
- `src/Acme.App/Pages/ShellPage.xaml` and `src/Acme.App/Pages/ShellPage.xaml.cs` (usage of incompatible behaviors package)

### Assessment Signals (Acme.App.csproj)
- Proposed target: `net10.0-windows10.0.26100.0`
- Mandatory issues:
  - `Project.0002` (target framework update required)
  - `NuGet.0001` for `Microsoft.Xaml.Behaviors.WinUI.Managed` (incompatible; no supported version suggested)
- Potential issues:
  - API behavioral/source changes (`Api.0002`/`Api.0003`), mostly around `System.Uri` and generated files.

### Package Actions
- Remove incompatible package `Microsoft.Xaml.Behaviors.WinUI.Managed` from `Acme.App.csproj`.
- Replace behavior-driven command invocation in XAML with native page `Loaded` event + code-behind command execution to preserve startup behavior.

### Risks
- Removing behaviors package can regress page initialization if command invocation is not preserved.
- WinUI generated code API warnings may surface after target framework move and need inline fixes.

### Decisions Made
- Keep command execution semantics by invoking `InitializeCommand` on page load from code-behind.
- Update TFM in this task and validate project-level build before moving to next app head.

**Done when**: Acme.App targets net10, restores/builds cleanly, and related tests/build validations pass without warnings in modified projects.
