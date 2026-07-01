# 07-final-validation-and-cleanup: Validate whole solution and close deferred compatibility work

Run final full-solution restore/build/test validation, close or explicitly track any deferred unsupported package resolution items, and verify no warnings remain in modified projects. Confirm the upgrade success criteria from the scenario, including compatibility and dependency consistency.

This task finalizes the scenario state and ensures artifacts reflect what changed and what (if anything) remains as documented follow-up.

## Research Findings

### Validation Scope
- Full solution build/restore on `src/Acme.App/Acme.App.sln`.
- Full test validation for `tests/Acme.Core.Tests` on upgraded TFM.
- Final package/reference cleanup for deferred compatibility residue.

### Deferred/Follow-up Review
- `Microsoft.Xaml.Behaviors.WinUI.Managed` was removed from `Acme.App.csproj` during app-head upgrade but its CPM entry remains and should be cleaned up if unused.
- Unsupported package handling was mostly resolved inline during app tasks; final task verifies no unresolved compile blockers remain.

### Constraints
- Preserve MAUI Windows 10 compatibility target (`net10.0-windows10.0.19041.0`).
- Continue without touching binary or `.exe` files.

**Done when**: Full solution build succeeds, tests pass, incompatibility/deferred items are resolved or documented, and upgrade artifacts are ready for completion.
