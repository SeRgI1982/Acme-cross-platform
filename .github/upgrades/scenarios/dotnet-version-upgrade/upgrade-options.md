# Upgrade Options — Acme.App solution

Assessment: 6 projects on modern .NET (net8.0), 3-tier dependency graph, 4 incompatible packages, and API incompatibility findings across app projects.

## Strategy

### Upgrade Strategy
The solution is modern-to-modern but has multiple application heads (WinForms, WPF, MAUI) and elevated compatibility risk, so an incremental app-first approach is safer.

| Value | Description |
|-------|-------------|
| All-at-Once | Upgrade all projects in one atomic pass; fastest but can keep the solution broken until everything is updated. |
| **Top-Down** (selected) | Upgrade entry-point applications first, then consolidate shared libraries after app upgrades are stabilized. |

## Project Structure

### Package Management
The solution has 6 projects, uses per-project package references, and does not use CPM yet.

| Value | Description |
|-------|-------------|
| **Central Package Management (CPM)** (selected) | Add Directory.Packages.props and centralize package versions for consistency across projects. |
| Per-Project (defer CPM to post-migration) | Keep package versions per project during migration and postpone CPM adoption until after stabilization. |

## Compatibility

### Unsupported Packages
Assessment found incompatible NuGet packages for the target framework, requiring a controlled resolution approach.

| Value | Description |
|-------|-------------|
| Resolve Inline | Research and replace each incompatible package in the same task with no deferred work. |
| **Defer Resolution** (selected) | Keep builds moving by isolating unresolved package work and create targeted follow-up resolution subtasks. |
| Compatibility Mode | Keep framework references with compatibility shims/suppressions; use only for constrained cases. |

### Unsupported API Handling
Assessment reports binary/source API incompatibilities that must be addressed as part of the upgrade tasks.

| Value | Description |
|-------|-------------|
| **Fix Inline** (selected) | Resolve API changes in the same task, including complex changes, with no deferred stubs. |
| Defer Complex Changes | Apply simple API replacements now and defer complex changes using temporary stubs plus follow-up tasks. |