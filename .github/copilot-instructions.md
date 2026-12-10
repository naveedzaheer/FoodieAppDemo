# GitHub Copilot Instructions

## Project Overview

This repository contains a modern web application built with:

- Frontend: Blazor WebAssembly (.NET 9 or later)
- Backend: ASP.NET Core Web API (.NET 9 or later)
- Authentication: Microsoft Entra ID / OAuth2 / OpenID Connect
- Data Access: Entity Framework Core
- API Style: RESTful APIs
- Deployment Target: Azure App Service, Azure Container Apps, or AKS

Always generate production-ready, maintainable, secure, and testable code.

---

## General Development Principles

- Follow clean architecture and separation of concerns.
- Prefer composition over inheritance.
- Avoid code duplication.
- Follow SOLID principles.
- Favor readability and maintainability over clever implementations.
- Generate strongly-typed code whenever possible.
- Use dependency injection for services.
- Do not introduce unnecessary third-party libraries.
- Always consider security, performance, observability, and scalability.

---

# Frontend Standards (Blazor WebAssembly)

## Blazor Guidelines

- Use .NET 9 or later for all Blazor code.
- Prefer Blazor WebAssembly for client-side interactivity.
- Use Razor components (.razor files) for all UI components.
- Keep components small and focused on a single responsibility.
- Use code-behind files (.razor.cs) for complex component logic.
- Leverage C# language features and strong typing.
- Use @inject for dependency injection in components.

## Component Design

- Create reusable, composable components.
- Use `[Parameter]` for component parameters.
- Use `[CascadingParameter]` sparingly for deeply nested data.
- Keep render logic separate from business logic.
- Prefer EventCallback<T> for parent-child communication.
- Follow accessibility (WCAG) standards.
- Use semantic HTML.

## State Management

- Use built-in dependency injection for services.
- Create state container services for shared application state.
- Use `StateHasChanged()` only when necessary.
- Prefer cascading values for global state when appropriate.
- Keep component state local where possible.
- Consider Fluxor or similar libraries for complex state management.

## HTTP Communication

- Use `HttpClient` injected via DI.
- Use `System.Net.Http.Json` extensions for JSON operations (`GetFromJsonAsync`, `PostAsJsonAsync`).
- Handle loading and error states in components.
- Use async/await for all HTTP calls.
- Implement retry logic and circuit breakers where appropriate.

## Styling

- Use CSS isolation (component.razor.css) for component-specific styles.
- Use global CSS for shared styles (wwwroot/css).
- Prefer CSS frameworks like Bootstrap 5, Tailwind CSS, or MudBlazor.
- Avoid inline styles unless absolutely necessary.
- Follow responsive design principles.
- Use CSS variables for theming.

## Navigation

- Use `NavigationManager` for programmatic navigation.
- Use `<NavLink>` for navigation menu items.
- Leverage routing with `@page` directives.
- Use route parameters and query strings appropriately.
- Implement authorization on routes with `[Authorize]` attribute.

## Error Handling

- Display user-friendly error messages.
- Log technical errors appropriately using `ILogger<T>`.
- Use try-catch blocks in event handlers and lifecycle methods.
- Implement error boundaries where appropriate.
- Handle HTTP errors gracefully (404, 401, 500, etc.).

## Forms and Validation

- Use `EditForm` for data entry forms.
- Use data annotations for model validation.
- Leverage `ValidationSummary` and `ValidationMessage` components.
- Use `InputText`, `InputNumber`, `InputDate` and other built-in input components.
- Implement custom validation logic when needed.
- Provide immediate feedback on validation errors.

## Performance

- Use `@key` directive to help the rendering system identify elements.
- Implement virtualization for large lists (`Virtualize` component).
- Lazy-load components and assemblies when appropriate.
- Minimize unnecessary re-renders with `ShouldRender()` override.
- Avoid capturing too much data in lambda expressions.
- Use `OnAfterRenderAsync` for expensive operations that don't need immediate rendering.

## JavaScript Interop

- Use JS interop sparingly; prefer C# when possible.
- Use `IJSRuntime` for invoking JavaScript functions.
- Dispose of `IJSObjectReference` and `DotNetObjectReference` properly.
- Handle exceptions from JavaScript calls.
- Prefer asynchronous JS interop calls.

## Testing

Generate:

- Component tests using bUnit
- Service unit tests using xUnit

Preferred frameworks:

- bUnit for Blazor component testing
- xUnit for unit testing
- FluentAssertions for test assertions
- Moq for mocking dependencies

---

# Backend Standards (ASP.NET Core)

## API Design

- Build RESTful APIs.
- Use proper HTTP verbs.
- Return appropriate HTTP status codes.
- Use consistent naming conventions.

Examples:

GET    /api/customers
GET    /api/customers/{id}
POST   /api/customers
PUT    /api/customers/{id}
DELETE /api/customers/{id}

## Controllers

- Keep controllers thin.
- Controllers should orchestrate, not contain business logic.
- Business logic belongs in services.

## Dependency Injection

- Use constructor injection.
- Do not manually create service instances.

## Entity Framework Core

- Use async methods.
- Use IQueryable appropriately.
- Avoid N+1 queries.
- Use projections when returning API models.
- Never expose entities directly to clients.

## DTOs

- Use DTOs for request and response models.
- Separate API contracts from domain entities.
- Prefer mapping extensions or AutoMapper only when justified.

## Validation

- Validate all external inputs.
- Use FluentValidation when available.
- Return meaningful validation errors.

---

# Security Standards

## Authentication

- Assume Microsoft Entra ID integration.
- Use OAuth2/OpenID Connect standards.
- Never bypass authorization.

## Authorization

- Use role-based or policy-based authorization.
- Always validate user permissions before data access.

## Secrets

- Never hardcode secrets.
- Use:
  - Azure Key Vault
  - Environment Variables
  - Managed Identity

## Input Validation

- Validate all user input.
- Protect against:
  - SQL Injection
  - XSS
  - CSRF
  - SSRF

---

# Logging & Observability

- Use structured logging.
- Use ILogger<T>.
- Include correlation IDs.
- Log warnings and errors appropriately.
- Do not log secrets or PII.

Preferred observability stack:

- Application Insights
- Azure Monitor
- OpenTelemetry

---

# Testing Requirements

## Backend Tests

Generate:

- Unit Tests
- Integration Tests

Preferred frameworks:

- xUnit
- FluentAssertions

## Frontend Tests

Generate:

- Component tests
- Service tests

Preferred frameworks:

- bUnit
- xUnit
- FluentAssertions

---

# Azure Guidance

When generating Azure deployment assets:

Prefer:

- Azure App Service
- Azure Container Apps
- AKS for large-scale workloads

Use:

- Managed Identity
- Key Vault
- Private Endpoints
- Application Insights

Avoid exposing services directly to the internet unless explicitly requested.

---

# API Documentation

Generate:

- OpenAPI / Swagger documentation
- XML comments for public APIs

Include examples where helpful.

---

# Data Platform Standards

## Primary Database

Azure Cosmos DB is the primary application database and state store.

Preferred API:
- Azure Cosmos DB for NoSQL

Do not generate:
- SQL Server
- PostgreSQL
- MySQL
- MongoDB
- Local file-based persistence

unless explicitly requested.

All application state must be persisted in Cosmos DB.

---

## Cosmos DB Design Principles

Design data models around:

- Partitioning strategy first
- High read scalability
- Eventual consistency where appropriate
- Minimal cross-partition queries
- Cost-efficient RU consumption

When generating schemas:

- Always identify a partition key.
- Include an id property.
- Use denormalized document designs.
- Avoid relational modeling patterns.
- Avoid joins whenever possible.

Example entity:

{
  "id": "order-123",
  "tenantId": "tenant-001",
  "status": "Processing",
  "createdUtc": "2026-07-16T12:00:00Z"
}

Preferred Partition Keys:

- tenantId
- customerId
- organizationId
- conversationId
- workflowId

Choose partition keys that evenly distribute data and align with query patterns.

---

## Repository Pattern

Use a repository abstraction for Cosmos DB access.

Preferred structure:

/Domain
/Application
/Infrastructure
/Api

Cosmos DB SDK usage belongs in Infrastructure.

Controllers should never directly access Cosmos DB.

---

## Cosmos DB SDK Standard

Use:

Azure.Cosmos

Prefer:

- Singleton CosmosClient
- Dependency Injection
- Async APIs
- Typed repositories

Example guidance:

- Use CreateItemAsync
- Use UpsertItemAsync
- Use PatchItemAsync when updating partial documents
- Use transactional batches when operating within a partition

Avoid synchronous calls.

---

## State Management

Application state should be stored in Cosmos DB.

Examples:

- User preferences
- Session state
- Workflow state
- Agent memory
- Long-running process state
- Application configuration metadata

Do not assume state is stored in-memory.

Applications must be resilient to restarts and scale-out events.

---

## Change Feed

When building event-driven functionality:

Prefer Cosmos DB Change Feed.

Use Change Feed for:

- Event processing
- Audit logging
- Notifications
- Workflow execution
- AI agent orchestration

Prefer Azure Functions or ASP.NET Core Background Services to process change events.

---

## Multi-Tenant Design

Assume multi-tenant architecture by default.

Each document should include:

- id
- tenantId
- createdUtc
- updatedUtc

All queries must be scoped by tenant.

Never generate code that allows cross-tenant access without explicit authorization.

---

## Security

Use:

- Managed Identity
- Azure RBAC
- Key Vault

Never hardcode:

- Cosmos connection strings
- Account keys
- Secrets

Prefer:

DefaultAzureCredential

for Azure-hosted workloads.

---

## Observability

Log:

- RU consumption
- Request latency
- Failed queries
- Throttling events (429)

Use:

- Application Insights
- OpenTelemetry
- Azure Monitor

Include correlation IDs in all requests.

---

## Performance Requirements

Generated code should:

- Minimize cross-partition queries
- Use pagination
- Use continuation tokens
- Use projections
- Use indexing-aware query patterns

Avoid:

- SELECT *
- Full container scans
- Excessive document updates

Always consider RU efficiency.

---

# Pull Request Expectations

Generated code should:

- Compile successfully
- Include appropriate tests
- Follow project conventions
- Include error handling
- Include logging where appropriate
- Consider security implications
- Be ready for code review

Always explain architectural decisions when introducing new patterns or dependencies.

---

## Configuration Management

- When adding ApiBaseUrl config, only include it in appsettings files under FoodieApp.BlazorUI and not in other projects' appsettings files.