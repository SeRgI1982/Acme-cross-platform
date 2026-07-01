# 06-upgrade-shared-libraries-and-tests: Upgrade shared libraries and test project to net10

Upgrade `src/Acme.Core`, `src/Acme.Infrastructure`, and `tests/Acme.Core.Tests` to net10 targets after application heads are migrated. This consolidates shared references, finalizes package compatibility alignment, and addresses deprecated/incompatible test package findings.

This task also ensures all project-to-project references remain valid and test projects run on the upgraded target framework.

**Done when**: Core, Infrastructure, and test projects target net10-compatible TFMs, restore/build succeeds, and test projects execute successfully.
