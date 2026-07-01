# 02-enable-central-package-management: Introduce centralized package version management

Add central package management for the solution by introducing `Directory.Packages.props` and normalizing package version declarations across projects. This aligns with the approved package management option and reduces drift while package compatibility fixes are applied.

The task includes preserving existing package identities while centralizing only versions so project behavior does not change unexpectedly.

**Done when**: `Directory.Packages.props` exists, projects consume centralized versions, and the solution restores/builds successfully after CPM adoption.
