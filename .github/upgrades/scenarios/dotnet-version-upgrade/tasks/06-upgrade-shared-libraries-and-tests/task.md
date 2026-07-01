# 06-upgrade-shared-libraries-and-tests: Upgrade shared libraries and test project to net10

Upgrade `src/Acme.Core`, `src/Acme.Infrastructure`, and `tests/Acme.Core.Tests` to net10 targets after application heads are migrated. This consolidates shared references, finalizes package compatibility alignment, and addresses deprecated/incompatible test package findings.

This task also ensures all project-to-project references remain valid and test projects run on the upgraded target framework.

## Research Findings

### Projects Affected
- `src/Acme.Core/Acme.Core.csproj` (`net8.0` -> `net10.0`)
- `src/Acme.Infrastructure/Acme.Infrastructure.csproj` (`net8.0` -> `net10.0`)
- `tests/Acme.Core.Tests/Acme.Core.Tests.csproj` (`net8.0-windows10.0.26100.0` -> `net10.0-windows10.0.26100.0`)

### Package/Dependency Notes
- Projects already use CPM (no per-project package versions).
- Test project package set remains CPM-driven and currently restore/builds successfully in earlier validation.
- Existing code-analysis warnings in Core (`CA2017`) are pre-existing and should be fixed in this task because Core is in scope.

### Decisions Made
- Upgrade shared/library and test TFMs in place to net10-compatible targets.
- Keep existing package identities under CPM unless build/test signals force a replacement.
- Preserve no-touch rule for binary and `.exe` files while validating.

**Done when**: Core, Infrastructure, and test projects target net10-compatible TFMs, restore/build succeeds, and test projects execute successfully.
