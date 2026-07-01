# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **MAUI Windows Compatibility**: Keep Windows target runnable on Windows 10 (use `*-windows10.0.19041.0`)

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## User Preferences
### Technical Preferences
- Ensure the Acme.App.Maui upgrade remains runnable on Windows 10 and does not drop Windows 10 compatibility.
- Continue execution without touching binary or .exe files.

## Key Decisions Log
- 2026-07-01: Confirmed upgrade target is net10.0 LTS with Windows 10 compatibility requirement for MAUI.
- 2026-07-01: User requested continuing the plan without modifying binary/.exe files.

## Upgrade Options
**Source**: .github/upgrades/scenarios/dotnet-version-upgrade/upgrade-options.md

### Strategy
- Upgrade Strategy: Top-Down

### Project Structure
- Package Management: Central Package Management (CPM)

### Compatibility
- Unsupported Packages: Defer Resolution (4 incompatible packages)
- Unsupported API Handling: Fix Inline

## Strategy
**Selected**: Top-Down (Application-First)
**Rationale**: All projects are already on modern .NET with multiple application heads and elevated compatibility risk; application-first sequencing reduces blast radius while keeping the upgrade incremental.

### Execution Constraints
- Upgrade application projects in priority order and validate each application build before moving to the next.
- Keep Acme.App.Maui Windows target on Windows 10 compatibility (`*-windows10.0.19041.0`) while moving to net10.0.
- Resolve API changes inline in each task; only defer unsupported package resolutions into focused follow-up subtasks when required.
- Introduce CPM as part of upgrade execution and keep package versions centralized across projects once established.
- Run full solution build and tests after application and library phases before marking final validation complete.