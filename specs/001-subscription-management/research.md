# Phase 0 Research

## Decision: Target platform and application framework

- **Decision**: ASP.NET Core Web API for the backend and Blazor WebAssembly for the frontend, targeting .NET 10.
- **Rationale**: The selected stack is cross-platform, uses C# across both projects, and directly matches stakeholder guidance. The installed SDK is .NET 10.
- **Alternatives considered**: A Blazor Server application was simpler for one process, but it did not match the stakeholder requirement for separate Web API and Blazor WebAssembly projects.

## Decision: In-memory subscription storage

- **Decision**: Use a singleton service containing a thread-safe collection keyed by normalized URL.
- **Rationale**: This is the simplest session lifetime storage and is safe for concurrent API requests. It is not persisted beyond backend process lifetime.
- **Alternatives considered**: A plain `List<string>` was simpler but less explicit about concurrent access. A database was rejected by MVP scope.

## Decision: URL normalization

- **Decision**: Normalize submitted values by trimming leading and trailing whitespace. Compare duplicate keys using ordinal, case-insensitive matching over the trimmed display value.
- **Rationale**: This satisfies duplicate prevention for the stated surrounding-whitespace edge case without claiming full URL validation or changing malformed user input. It does not fetch or validate the URL.
- **Alternatives considered**: `Uri` canonicalization could reject or rewrite malformed inputs and introduces validation behavior not required by the MVP.

## Decision: API contract

- **Decision**: Use `GET /api/subscriptions` and `POST /api/subscriptions`.
- **Rationale**: The two operations map directly to the two MVP requirements and align with the repository's HTTP project conventions.
- **Alternatives considered**: A single endpoint for both operations was rejected because it obscures HTTP semantics.

## Decision: Validation and errors

- **Decision**: Reject empty/whitespace submissions and duplicate keys with HTTP 400 responses; surface inline error text in the Blazor page.
- **Rationale**: It provides an observable API contract and an inline UI behavior required by the spec.
- **Alternatives considered**: Silent rejection and client-only duplicate checks were rejected because they would leave the API contract inconsistent and duplicate behavior untestable.

## Decision: Local configuration

- **Decision**: Backend listens on `http://localhost:5151` and frontend on `http://localhost:5213`. Store the backend base URL in frontend `wwwroot/appsettings.json` and allow only the configured frontend origin in backend CORS.
- **Rationale**: These ports match stakeholder documentation and support deterministic local startup.
- **Alternatives considered**: Hardcoding the API URL or allowing wildcard CORS was rejected by the constitution.

## Decision: Testing

- **Decision**: Use xUnit for backend behavior and API integration tests and bUnit for Blazor component behavior.
- **Rationale**: Focused tests cover add/list, duplicate/empty rejection, UI empty state, inline errors, and API/CORS contracts without testing implementation details.
- **Alternatives considered**: Manual-only validation was rejected because the constitution requires automated observable behavior checks.
