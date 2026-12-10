# 02-upgrade-projects-and-packages: Upgrade all projects to .NET 10 and update required packages

## Objective
Apply the all-at-once framework and package upgrade across solution projects with minimal, compatibility-focused changes.

## Scope Inventory
- **Projects in scope**: `FoodieApp.Api`, `FoodieApp.Application`, `FoodieApp.BlazorUI`, `FoodieApp.DbReset`, `FoodieApp.Domain`, `FoodieApp.ExcelSync`, `FoodieApp.Infrastructure`, `FoodieApp.Tests`
- **Distinct concerns**:
  - Target framework updates from `net9.0` to `net10.0` (7 projects)
  - Recommended package version bumps from assessment
  - Inline fixes for upgrade-related compile/API incompatibilities
- **Current TFM state confirmed from csproj files**:
  - Already `net10.0`: `FoodieApp.BlazorUI`
  - Still `net9.0`: `FoodieApp.Api`, `FoodieApp.Application`, `FoodieApp.DbReset`, `FoodieApp.Domain`, `FoodieApp.ExcelSync`, `FoodieApp.Infrastructure`, `FoodieApp.Tests`

## Assessment Findings by Project
- **FoodieApp.Api**: 3 issues (`Project.0002`, `NuGet.0002`, `Api.0003`)
  - Package action: `Microsoft.AspNetCore.OpenApi` `9.0.18` → `10.0.16`
  - Behavioral API signal in `Program.cs` (`AddConsole`)
- **FoodieApp.Application**: 9 issues (`Project.0002`, multiple `Api.0003` behavioral signals around `Uri.TryCreate`)
  - No mandatory package bump flagged
- **FoodieApp.BlazorUI**: 0 issues; already on `net10.0`
- **FoodieApp.DbReset**: 1 issue (`Project.0002`) — TFM update only
- **FoodieApp.Domain**: 1 issue (`Project.0002`) — TFM update only
- **FoodieApp.ExcelSync**: 9 issues (`Project.0002`, `NuGet.0002`, `Api.0003`)
  - Package actions to `10.0.16`: `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.Configuration.Binder`, `Microsoft.Extensions.Configuration.EnvironmentVariables`, `Microsoft.Extensions.Configuration.Json`, `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Logging`, `Microsoft.Extensions.Logging.Console`
- **FoodieApp.Infrastructure**: 7 issues (`Project.0002`, `NuGet.0002`, `Api.0001`, `Api.0002`)
  - Package actions: `Microsoft.Extensions.Logging` `9.0.1` → `10.0.16`; `Microsoft.Extensions.Options.ConfigurationExtensions` `10.0.10` → `10.0.16`
  - API/source/binary compatibility signals in `ServiceCollectionExtensions.cs`
- **FoodieApp.Tests**: 9 issues (`Project.0002`, `NuGet.0002`, `Api.0003`)
  - Package action: `Microsoft.AspNetCore.Mvc.Testing` `9.0.1` → `10.0.16`
  - Behavioral signals in integration tests (`HttpContent.ReadFromJsonAsync` usage)

## Execution Plan
1. Update all non-Blazor project TFMs to `net10.0`.
2. Apply assessment-recommended package version upgrades in project files.
3. Restore/build solution and resolve any resulting compile issues inline.
4. Keep all edits minimal and architecture-preserving.

**Done when**: All applicable projects target `net10.0`, required package updates are applied, restore succeeds, and upgrade-related compilation issues from framework/package changes are resolved.
