# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [FoodieApp.Api\FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)
  - [FoodieApp.Application\FoodieApp.Application.csproj](#foodieappapplicationfoodieappapplicationcsproj)
  - [FoodieApp.BlazorUI\FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)
  - [FoodieApp.DbReset\FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)
  - [FoodieApp.Domain\FoodieApp.Domain.csproj](#foodieappdomainfoodieappdomaincsproj)
  - [FoodieApp.ExcelSync\FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)
  - [FoodieApp.Infrastructure\FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)
  - [FoodieApp.Tests\FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 8 | 7 require upgrade |
| Total NuGet Packages | 210 | 11 need upgrade |
| Total Code Files | 22 |  |
| Total Code Files with Incidents | 13 |  |
| Total Lines of Code | 1934 |  |
| Total Number of Issues | 39 |  |
| Estimated LOC to modify | 21+ | at least 1.1% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [FoodieApp.Api\FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj) | net9.0 | 🟢 Low | 1 | 1 | 0 | 1+ | AspNetCore, Sdk Style = True |
| [FoodieApp.Application\FoodieApp.Application.csproj](#foodieappapplicationfoodieappapplicationcsproj) | net9.0 | 🟢 Low | 0 | 8 | 0 | 8+ | ClassLibrary, Sdk Style = True |
| [FoodieApp.BlazorUI\FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | net10.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |
| [FoodieApp.DbReset\FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | net9.0 | 🟢 Low | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [FoodieApp.Domain\FoodieApp.Domain.csproj](#foodieappdomainfoodieappdomaincsproj) | net9.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [FoodieApp.ExcelSync\FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | net9.0 | 🟢 Low | 7 | 1 | 0 | 1+ | DotNetCoreApp, Sdk Style = True |
| [FoodieApp.Infrastructure\FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj) | net9.0 | 🟢 Low | 2 | 4 | 0 | 4+ | ClassLibrary, Sdk Style = True |
| [FoodieApp.Tests\FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | net9.0 | 🟢 Low | 1 | 7 | 0 | 7+ | DotNetCoreApp, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 199 | 94.8% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 11 | 5.2% |
| ***Total NuGet Packages*** | ***210*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 3 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 17 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2743 |  |
| ***Total APIs Analyzed*** | ***2764*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Azure.Core | 1.19.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Azure.Core | 1.44.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Castle.Core | 5.1.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| ClosedXML | 0.104.2 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| ClosedXML.Parser | 1.2.0 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| coverlet.collector | 6.0.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| DocumentFormat.OpenXml | 3.1.1 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| DocumentFormat.OpenXml.Framework | 3.1.1 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| ExcelNumberFormat | 1.1.0 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| FluentAssertions | 8.10.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| FluentValidation | 12.1.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Application.csproj](#foodieappapplicationfoodieappapplicationcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| FluentValidation.AspNetCore | 11.3.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| FluentValidation.DependencyInjectionExtensions | 11.11.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.AspNetCore.App.Internal.Assets | 10.0.15 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Authorization | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components.Analyzers | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components.Forms | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components.Web | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components.WebAssembly | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Metadata | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.AspNetCore.Mvc.Testing | 9.0.1 | 10.0.16 | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.OpenApi | 9.0.18 | 10.0.16 | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.TestHost | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Azure.Cosmos | 3.44.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.Azure.Cosmos | 3.61.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 1.0.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Bcl.HashCode | 1.1.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.CodeCoverage | 17.12.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.CSharp | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.Extensions.ApiDescription.Server | 6.0.5 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration | 10.0.10 | 10.0.16 | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.10 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Binder | 10.0.10 | 10.0.16 | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Configuration.CommandLine | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.EnvironmentVariables | 10.0.10 | 10.0.16 | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Configuration.EnvironmentVariables | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.FileExtensions | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.FileExtensions | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Json | 10.0.10 | 10.0.16 | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Configuration.Json | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.UserSecrets | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 10.0.10 | 10.0.16 | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.DependencyInjection | 9.0.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.10 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyModel | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Physical | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Physical | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.FileSystemGlobbing | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.FileSystemGlobbing | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting.Abstractions | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging | 10.0.10 | 10.0.16 | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging | 9.0.1 | 10.0.16 | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging.Abstractions | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 9.0.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Configuration | 10.0.10 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Configuration | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Console | 10.0.10 | 10.0.16 | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging.Console | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.EventLog | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.EventSource | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Options | 10.0.10 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.10 | 10.0.16 | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Primitives | 10.0.10 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Extensions.Validation | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.JSInterop | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.JSInterop.WebAssembly | 10.0.10 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.NET.ILLink.Tasks | 10.0.15 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.NET.Sdk.WebAssembly.Pack | 10.0.15 |  | [FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj) | ✅Compatible |
| Microsoft.NET.Test.Sdk | 17.12.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.NETCore.Platforms | 1.1.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.NETCore.Targets | 1.1.3 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.OpenApi | 1.6.22 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.TestPlatform.ObjectModel | 17.12.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.TestPlatform.TestHost | 17.12.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Microsoft.Win32.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Microsoft.Win32.SystemEvents | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Moq | 4.20.72 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| NETStandard.Library | 1.6.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Newtonsoft.Json | 10.0.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.4 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Application.csproj](#foodieappapplicationfoodieappapplicationcsproj)<br/>[FoodieApp.BlazorUI.csproj](#foodieappblazoruifoodieappblazoruicsproj)<br/>[FoodieApp.Domain.csproj](#foodieappdomainfoodieappdomaincsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| RBush | 4.0.0 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.native.System | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.native.System.IO.Compression | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.native.System.Net.Http | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.native.System.Security.Cryptography.Apple | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.Apple | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.rhel.7-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| SixLabors.Fonts | 1.0.0 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| Swashbuckle.AspNetCore | 7.2.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.Swagger | 7.2.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerGen | 7.2.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerUI | 7.2.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.AppContext | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Buffers | 4.5.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.ClientModel | 1.1.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Collections | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Collections.Concurrent | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Collections.Immutable | 1.7.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Collections.NonGeneric | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Collections.Specialized | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.ComponentModel | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.ComponentModel.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.ComponentModel.TypeConverter | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Configuration.ConfigurationManager | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Console | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Diagnostics.Debug | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 10.0.10 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 6.0.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 8.0.1 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Diagnostics.EventLog | 9.0.1 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Diagnostics.Tools | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Diagnostics.Tracing | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Drawing.Common | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Dynamic.Runtime | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Globalization | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Globalization.Calendars | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Globalization.Extensions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO.Compression | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO.Compression.ZipFile | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO.FileSystem | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO.FileSystem.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.IO.Packaging | 8.0.1 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| System.IO.Pipelines | 10.0.10 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| System.Linq | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Linq.Expressions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Memory | 4.5.4 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Memory | 4.5.5 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Memory.Data | 1.0.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Memory.Data | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Net.Http | 4.3.4 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Net.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Net.Sockets | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Numerics.Vectors | 4.5.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.ObjectModel | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.Emit | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.Emit.ILGeneration | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.Emit.Lightweight | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.Extensions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.Metadata | 1.6.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Reflection.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Reflection.TypeExtensions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Resources.ResourceManager | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime | 4.3.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Runtime.Extensions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.Handles | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.InteropServices | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.InteropServices.RuntimeInformation | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.Numerics | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.Serialization.Formatters | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Runtime.Serialization.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.AccessControl | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Security.Cryptography.Algorithms | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.Cng | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.Csp | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.Encoding | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.Primitives | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Cryptography.ProtectedData | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Security.Cryptography.X509Certificates | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Security.Permissions | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Text.Encoding | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Text.Encoding.Extensions | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Text.Encodings.Web | 10.0.10 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| System.Text.Encodings.Web | 4.7.2 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Text.Encodings.Web | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Text.Json | 10.0.10 |  | [FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj) | ✅Compatible |
| System.Text.Json | 4.6.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Text.Json | 6.0.10 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Text.RegularExpressions | 4.3.1 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Threading | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Threading.Tasks | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Threading.Tasks.Extensions | 4.5.4 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Threading.Timer | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.ValueTuple | 4.5.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Windows.Extensions | 6.0.0 |  | [FoodieApp.Api.csproj](#foodieappapifoodieappapicsproj)<br/>[FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj)<br/>[FoodieApp.ExcelSync.csproj](#foodieappexcelsyncfoodieappexcelsynccsproj)<br/>[FoodieApp.Infrastructure.csproj](#foodieappinfrastructurefoodieappinfrastructurecsproj)<br/>[FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| System.Xml.ReaderWriter | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Xml.XDocument | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| System.Xml.XmlDocument | 4.3.0 |  | [FoodieApp.DbReset.csproj](#foodieappdbresetfoodieappdbresetcsproj) | ✅Compatible |
| xunit | 2.9.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.abstractions | 2.0.3 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.analyzers | 1.16.0 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.assert | 2.9.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.core | 2.9.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.extensibility.core | 2.9.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.extensibility.execution | 2.9.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |
| xunit.runner.visualstudio | 2.8.2 |  | [FoodieApp.Tests.csproj](#foodieapptestsfoodieapptestscsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Net.Http.HttpContent | 7 | 33.3% | Behavioral Change |
| T:System.Uri | 6 | 28.6% | Behavioral Change |
| M:Microsoft.Extensions.Logging.ConsoleLoggerExtensions.AddConsole(Microsoft.Extensions.Logging.ILoggingBuilder) | 2 | 9.5% | Behavioral Change |
| M:System.Uri.TryCreate(System.String,System.UriKind,System.Uri@) | 2 | 9.5% | Behavioral Change |
| M:Microsoft.Extensions.Configuration.ConfigurationBinder.Get''1(Microsoft.Extensions.Configuration.IConfiguration) | 2 | 9.5% | Binary Incompatible |
| M:System.TimeSpan.FromSeconds(System.Int64) | 1 | 4.8% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions.Configure''1(Microsoft.Extensions.DependencyInjection.IServiceCollection,Microsoft.Extensions.Configuration.IConfiguration) | 1 | 4.8% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;FoodieApp.Api.csproj</b><br/><small>net9.0</small>"]
    P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
    P3["<b>📦&nbsp;FoodieApp.BlazorUI.csproj</b><br/><small>net10.0</small>"]
    P4["<b>📦&nbsp;FoodieApp.DbReset.csproj</b><br/><small>net9.0</small>"]
    P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
    P6["<b>📦&nbsp;FoodieApp.ExcelSync.csproj</b><br/><small>net9.0</small>"]
    P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
    P8["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
    P1 --> P7
    P1 --> P2
    P2 --> P5
    P3 --> P5
    P6 --> P7
    P6 --> P2
    P6 --> P5
    P7 --> P2
    P7 --> P5
    P8 --> P7
    P8 --> P2
    P8 --> P5
    P8 --> P1
    click P1 "#foodieappapifoodieappapicsproj"
    click P2 "#foodieappapplicationfoodieappapplicationcsproj"
    click P3 "#foodieappblazoruifoodieappblazoruicsproj"
    click P4 "#foodieappdbresetfoodieappdbresetcsproj"
    click P5 "#foodieappdomainfoodieappdomaincsproj"
    click P6 "#foodieappexcelsyncfoodieappexcelsynccsproj"
    click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
    click P8 "#foodieapptestsfoodieapptestscsproj"

```

## Project Details

<a id="foodieappapifoodieappapicsproj"></a>
### FoodieApp.Api\FoodieApp.Api.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 5
- **Number of Files with Incidents**: 2
- **Lines of Code**: 380
- **Estimated LOC to modify**: 1+ (at least 0.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P8["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
        click P8 "#foodieapptestsfoodieapptestscsproj"
    end
    subgraph current["FoodieApp.Api.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.Api.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappapifoodieappapicsproj"
    end
    subgraph downstream["Dependencies (2"]
        P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
        click P2 "#foodieappapplicationfoodieappapplicationcsproj"
    end
    P8 --> MAIN
    MAIN --> P7
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 482 |  |
| ***Total APIs Analyzed*** | ***483*** |  |

<a id="foodieappapplicationfoodieappapplicationcsproj"></a>
### FoodieApp.Application\FoodieApp.Application.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 4
- **Number of Files**: 6
- **Number of Files with Incidents**: 3
- **Lines of Code**: 185
- **Estimated LOC to modify**: 8+ (at least 4.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (4)"]
        P1["<b>📦&nbsp;FoodieApp.Api.csproj</b><br/><small>net9.0</small>"]
        P6["<b>📦&nbsp;FoodieApp.ExcelSync.csproj</b><br/><small>net9.0</small>"]
        P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P8["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
        click P1 "#foodieappapifoodieappapicsproj"
        click P6 "#foodieappexcelsyncfoodieappexcelsynccsproj"
        click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
        click P8 "#foodieapptestsfoodieapptestscsproj"
    end
    subgraph current["FoodieApp.Application.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappapplicationfoodieappapplicationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        click P5 "#foodieappdomainfoodieappdomaincsproj"
    end
    P1 --> MAIN
    P6 --> MAIN
    P7 --> MAIN
    P8 --> MAIN
    MAIN --> P5

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 8 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 703 |  |
| ***Total APIs Analyzed*** | ***711*** |  |

<a id="foodieappblazoruifoodieappblazoruicsproj"></a>
### FoodieApp.BlazorUI\FoodieApp.BlazorUI.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 24
- **Lines of Code**: 139
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FoodieApp.BlazorUI.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.BlazorUI.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#foodieappblazoruifoodieappblazoruicsproj"
    end
    subgraph downstream["Dependencies (1"]
        P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        click P5 "#foodieappdomainfoodieappdomaincsproj"
    end
    MAIN --> P5

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="foodieappdbresetfoodieappdbresetcsproj"></a>
### FoodieApp.DbReset\FoodieApp.DbReset.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 1
- **Number of Files with Incidents**: 1
- **Lines of Code**: 100
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FoodieApp.DbReset.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.DbReset.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappdbresetfoodieappdbresetcsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 179 |  |
| ***Total APIs Analyzed*** | ***179*** |  |

<a id="foodieappdomainfoodieappdomaincsproj"></a>
### FoodieApp.Domain\FoodieApp.Domain.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 5
- **Number of Files**: 1
- **Number of Files with Incidents**: 1
- **Lines of Code**: 72
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (5)"]
        P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        P3["<b>📦&nbsp;FoodieApp.BlazorUI.csproj</b><br/><small>net10.0</small>"]
        P6["<b>📦&nbsp;FoodieApp.ExcelSync.csproj</b><br/><small>net9.0</small>"]
        P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P8["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
        click P2 "#foodieappapplicationfoodieappapplicationcsproj"
        click P3 "#foodieappblazoruifoodieappblazoruicsproj"
        click P6 "#foodieappexcelsyncfoodieappexcelsynccsproj"
        click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
        click P8 "#foodieapptestsfoodieapptestscsproj"
    end
    subgraph current["FoodieApp.Domain.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappdomainfoodieappdomaincsproj"
    end
    P2 --> MAIN
    P3 --> MAIN
    P6 --> MAIN
    P7 --> MAIN
    P8 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 52 |  |
| ***Total APIs Analyzed*** | ***52*** |  |

<a id="foodieappexcelsyncfoodieappexcelsynccsproj"></a>
### FoodieApp.ExcelSync\FoodieApp.ExcelSync.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 3
- **Dependants**: 0
- **Number of Files**: 1
- **Number of Files with Incidents**: 2
- **Lines of Code**: 348
- **Estimated LOC to modify**: 1+ (at least 0.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FoodieApp.ExcelSync.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.ExcelSync.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappexcelsyncfoodieappexcelsynccsproj"
    end
    subgraph downstream["Dependencies (3"]
        P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
        click P2 "#foodieappapplicationfoodieappapplicationcsproj"
        click P5 "#foodieappdomainfoodieappdomaincsproj"
    end
    MAIN --> P7
    MAIN --> P2
    MAIN --> P5

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 479 |  |
| ***Total APIs Analyzed*** | ***480*** |  |

<a id="foodieappinfrastructurefoodieappinfrastructurecsproj"></a>
### FoodieApp.Infrastructure\FoodieApp.Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 3
- **Number of Files**: 4
- **Number of Files with Incidents**: 2
- **Lines of Code**: 460
- **Estimated LOC to modify**: 4+ (at least 0.9% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P1["<b>📦&nbsp;FoodieApp.Api.csproj</b><br/><small>net9.0</small>"]
        P6["<b>📦&nbsp;FoodieApp.ExcelSync.csproj</b><br/><small>net9.0</small>"]
        P8["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
        click P1 "#foodieappapifoodieappapicsproj"
        click P6 "#foodieappexcelsyncfoodieappexcelsynccsproj"
        click P8 "#foodieapptestsfoodieapptestscsproj"
    end
    subgraph current["FoodieApp.Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieappinfrastructurefoodieappinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (2"]
        P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        click P2 "#foodieappapplicationfoodieappapplicationcsproj"
        click P5 "#foodieappdomainfoodieappdomaincsproj"
    end
    P1 --> MAIN
    P6 --> MAIN
    P8 --> MAIN
    MAIN --> P2
    MAIN --> P5

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 3 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 520 |  |
| ***Total APIs Analyzed*** | ***524*** |  |

<a id="foodieapptestsfoodieapptestscsproj"></a>
### FoodieApp.Tests\FoodieApp.Tests.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 4
- **Dependants**: 0
- **Number of Files**: 4
- **Number of Files with Incidents**: 2
- **Lines of Code**: 250
- **Estimated LOC to modify**: 7+ (at least 2.8% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FoodieApp.Tests.csproj"]
        MAIN["<b>📦&nbsp;FoodieApp.Tests.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#foodieapptestsfoodieapptestscsproj"
    end
    subgraph downstream["Dependencies (4"]
        P7["<b>📦&nbsp;FoodieApp.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P2["<b>📦&nbsp;FoodieApp.Application.csproj</b><br/><small>net9.0</small>"]
        P5["<b>📦&nbsp;FoodieApp.Domain.csproj</b><br/><small>net9.0</small>"]
        P1["<b>📦&nbsp;FoodieApp.Api.csproj</b><br/><small>net9.0</small>"]
        click P7 "#foodieappinfrastructurefoodieappinfrastructurecsproj"
        click P2 "#foodieappapplicationfoodieappapplicationcsproj"
        click P5 "#foodieappdomainfoodieappdomaincsproj"
        click P1 "#foodieappapifoodieappapicsproj"
    end
    MAIN --> P7
    MAIN --> P2
    MAIN --> P5
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 7 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 328 |  |
| ***Total APIs Analyzed*** | ***335*** |  |

