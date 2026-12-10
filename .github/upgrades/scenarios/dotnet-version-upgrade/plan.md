# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade all projects in FoodieApp.slnx to .NET 10 while preserving runtime compatibility and existing architecture.
**Scope**: 8 projects (API, Blazor UI, libraries, utilities, and tests) with low-to-moderate upgrade impact and targeted package updates.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: The solution is fully modern and SDK-style, with manageable risk signals, so an atomic pass minimizes migration overhead.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | 8 modern SDK-style projects with low complexity support a single coordinated upgrade pass. |
| Package Management | Per-Project (defer CPM to post-migration) | Avoid adding CPM migration churn during the framework upgrade; keep package edits focused and minimal. |
| Unsupported API Handling | Fix Inline | The assessed API incompatibilities are limited enough to resolve directly during the upgrade task. |

## Tasks

### 01-prerequisites-and-sdk-alignment: Verify SDK and baseline upgrade prerequisites

Validate that the repository can build against .NET 10 tooling and that solution-level configuration is aligned for the upgrade. This includes checking `global.json` compatibility (if present), confirming .NET 10 SDK availability, and capturing any prerequisite blockers before project file edits begin.

This task also establishes a clean baseline for the all-at-once pass so framework and package updates can be applied once across the full solution rather than incrementally.

**Done when**: .NET 10 SDK/tooling prerequisites are validated, required baseline config changes are applied, and the repository is ready for coordinated project upgrades.

### 02-upgrade-projects-and-packages: Upgrade all projects to .NET 10 and update required packages

Apply the core all-at-once migration across all relevant projects in the solution: API, Blazor WebAssembly UI, class libraries, utility apps, and test projects. Update target frameworks to `net10.0` where needed, apply the package version updates flagged by assessment, and fix upgrade-related compile issues inline.

Keep changes scoped to compatibility work only: preserve existing project structure, architecture, and coding conventions while addressing API/source/binary incompatibilities and framework/package alignment.

**Done when**: All applicable projects target `net10.0`, required package updates are applied, restore succeeds, and upgrade-related compilation issues from framework/package changes are resolved.

### 03-final-validation-and-cleanup: Run full validation and document deferred package-management follow-up

Run full-solution validation after the coordinated upgrade pass, including build and tests, and fix any remaining upgrade-related issues discovered by integration-level compilation or test execution. Ensure no upgrade warnings or errors remain in modified projects.

Because package management was intentionally kept per-project during migration, record a deferred recommendation to evaluate Central Package Management post-upgrade once all projects are stable on a single target framework.

**Done when**: Full solution build succeeds, tests pass, upgrade-related warnings/errors are resolved, and deferred CPM recommendation is documented for post-upgrade cleanup.
