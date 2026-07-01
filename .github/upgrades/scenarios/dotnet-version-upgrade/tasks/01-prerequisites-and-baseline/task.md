# 01-prerequisites-and-baseline: Verify SDK/tooling and establish net10 baseline

Validate local/tooling prerequisites for net10.0, confirm global.json compatibility if present, and capture a clean baseline build/test state before code upgrades begin. This task sets the safety baseline for the rest of execution and confirms the working branch is ready for sequential upgrade commits.

This task also confirms that current MAUI Windows compatibility requirements are explicit before project edits begin, so later TFM updates retain `windows10.0.19041.0` compatibility.

**Done when**: .NET 10 SDK readiness is verified, baseline build/test status is captured, and upgrade prerequisites are documented in task artifacts.
