# 05-upgrade-acme-app-wpf: Upgrade WPF app and resolve high-volume API/package incompatibilities

Upgrade `src/Acme.App.Wpf/Acme.App.Wpf.csproj` to net10 Windows and resolve the largest concentration of mandatory compatibility issues (binary/source API incompatibilities and package incompatibilities). This task is isolated because assessment indicates significantly higher risk and issue volume than other projects.

Work includes package replacement/removal decisions per approved options, inline API fixes, and validation of WPF behavior-affecting changes.

**Done when**: WPF project targets net10-windows, incompatible package/API issues are resolved per task scope, and the project builds warning-free.
