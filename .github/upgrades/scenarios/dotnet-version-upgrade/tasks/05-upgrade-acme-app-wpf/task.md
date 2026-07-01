# 05-upgrade-acme-app-wpf: Upgrade WPF app and resolve high-volume API/package incompatibilities

Upgrade `src/Acme.App.Wpf/Acme.App.Wpf.csproj` to net10 Windows and resolve the largest concentration of mandatory compatibility issues (binary/source API incompatibilities and package incompatibilities). This task is isolated because assessment indicates significantly higher risk and issue volume than other projects.

Work includes package replacement/removal decisions per approved options, inline API fixes, and validation of WPF behavior-affecting changes.

## Research Findings

### Projects Affected
- `src/Acme.App.Wpf/Acme.App.Wpf.csproj` (primary)
- `src/Acme.App.Wpf/Pages/ShellPage.xaml`
- `src/Acme.App.Wpf/Pages/ShellPage.xaml.cs`

### Assessment Signals
- Proposed target framework: `net10.0-windows`.
- Incompatible packages identified for WPF project:
  - `BusyIndicators` (no supported replacement version reported)
  - `Microsoft.Xaml.Behaviors.Wpf` (recommended compatible version `1.1.39`)
- High API incompatibility volume, with WPF/XAML interaction patterns requiring inline fixes.

### Package/API Decisions
- Remove `BusyIndicators` package and replace `BusyMask` usage in XAML with native WPF controls (overlay + `ProgressBar` + text).
- Keep behaviors-based command trigger pattern, but align `Microsoft.Xaml.Behaviors.Wpf` to compatible version in CPM.
- Upgrade WPF TFM to `net10.0-windows`.

### Risks
- Removal of BusyIndicators may affect visual busy UX if overlay binding is incorrect.
- XAML namespace and trigger behavior must remain valid after package alignment.

**Done when**: WPF project targets net10-windows, incompatible package/API issues are resolved per task scope, and the project builds warning-free.
