# 04-upgrade-acme-app-maui: Upgrade MAUI app to net10 targets while preserving Windows 10 compatibility

Upgrade `src/Acme.App.Maui/Acme.App.Maui.csproj` from net8 to net10 platform targets and fix MAUI/API compatibility issues found by assessment. This task must preserve Windows compatibility by keeping the Windows target pinned to a Windows 10-capable TFM (`net10.0-windows10.0.19041.0`).

The task includes validating Android/iOS/MacCatalyst target updates and ensuring MAUI package references remain consistent under CPM.

**Done when**: MAUI project targets net10 platform TFMs including `net10.0-windows10.0.19041.0`, the project restores/builds, and no warnings remain in modified MAUI-related projects.
