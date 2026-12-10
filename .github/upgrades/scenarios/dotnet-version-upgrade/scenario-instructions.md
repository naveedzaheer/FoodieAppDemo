# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **Change Scope**: Keep changes minimal and aligned with existing architecture and coding conventions

## Source Control
- **Source Branch**: master
- **Working Branch**: dotnet-version-upgrade-net10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Package Management: Per-Project (defer CPM to post-migration)

### Compatibility
- Unsupported API Handling: Fix Inline

## Strategy
**Selected**: All-At-Once
**Rationale**: The solution has 8 modern SDK-style projects with mostly low-risk compatibility findings, so one coordinated upgrade pass minimizes overhead and keeps the workflow simple.

### Execution Constraints
- Upgrade all projects in one coordinated pass with no tier-based phasing.
- Apply TFM and package updates across solution scope before resolving compile issues.
- Fix all upgrade-related compile issues inline; do not defer via stubs.
- Run full solution build and tests after the coordinated upgrade changes are complete.
- Preserve existing architecture and coding conventions; avoid non-essential refactors.
