# 03-upgrade-acme-app-winforms: Upgrade Acme.App to net10 with package/API compatibility fixes

Upgrade `src/Acme.App/Acme.App.csproj` and directly-related dependencies to net10.0, addressing incompatible packages and API/behavioral changes identified for the WinForms head. This isolates WinForms-specific risk from other app heads and keeps validation localized.

Changes include updating target framework declarations, adapting code for breaking API usage, and maintaining runtime behavior parity where practical.

**Done when**: Acme.App targets net10, restores/builds cleanly, and related tests/build validations pass without warnings in modified projects.
