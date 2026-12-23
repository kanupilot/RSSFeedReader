# Implementation Plan: MVP Subscription Management

**Branch**: `001-subscription-management` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

## Summary

Build a minimal ASP.NET Core Web API and Blazor WebAssembly application that lets one local user add and view RSS/Atom subscription URLs for the current application session. The backend will expose add/list operations backed by an in-memory thread-safe store. The frontend will submit and render trimmed, unique URLs and show inline empty/duplicate errors. Feed retrieval, parsing, persistence, removal, and other post-MVP behavior are excluded.

## Technical Context

**Language/Version**: C# on .NET 10 (SDK 10.0.405 verified in the development environment)

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, System.Text.Json, xUnit, bUnit

**Storage**: In-memory concurrent collection in the backend process; no database or file persistence

**Testing**: Focused xUnit backend tests and bUnit component tests, plus one integration contract/CORS check

**Target Platform**: Local ASP.NET Core backend and browser-hosted Blazor WASM on Windows, macOS, or Linux

**Project Type**: Web application with separate frontend and backend projects

**Performance Goals**: Support at least five subscriptions with immediate UI updates and no noticeable delay for local use

**Constraints**: MVP scope only; no network feed operations, persistence, authentication, removal, or feed validation; CORS and API ports must match

**Scale/Scope**: One local user, one backend process, a small current-session subscription list

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Gate | Status | Evidence |
|---|---|---|
| MVP scope preserved | PASS | Plan covers only add/list and explicitly excludes feed fetching and persistence |
| Security by default | PASS | No secrets or remote feed operations; explicit CORS; API input is trimmed; UI and API contracts reject empty values |
| Maintainable separation | PASS | Backend API/store owns data; Blazor UI owns input and presentation |
| Test/quality gates | PASS | Backend and UI tests are included for success and rejection cases; contract/CORS integration remains required |
| Operational clarity | PASS | Explicit API URL and port configuration with launch settings and appsettings |

No constitution exception is required.

## Project Structure

### Documentation (this feature)

```text
specs/001-subscription-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── subscriptions-api.md
└── tasks.md
```

### Source Code (repository root)

```text
backend/
└── RSSFeedReader.Api/
    ├── Models/
    ├── Services/
    ├── Properties/
    ├── Program.cs
    └── RSSFeedReader.Api.csproj

frontend/
└── RSSFeedReader.UI/
    ├── Layout/
    ├── Pages/
    ├── Services/
    ├── wwwroot/
    ├── Program.cs
    └── RSSFeedReader.UI.csproj

tests/
├── RSSFeedReader.Api.Tests/
└── RSSFeedReader.UI.Tests/
```

**Structure Decision**: Use a two-project web application: `backend/RSSFeedReader.Api` for the REST API and in-memory store, and `frontend/RSSFeedReader.UI` for the Blazor WebAssembly UI. Keep focused test projects outside the application projects. This matches the stakeholder architecture and avoids introducing database or feed-processing dependencies in the MVP.

## Post-Design Constitution Re-check

| Gate | Status | Evidence |
|---|---|---|
| MVP scope preserved | PASS | The data model, API, and quickstart cover add/list only; no feed, persistence, removal, or polling design is present |
| Security by default | PASS | The contract trims input, rejects empty values, uses explicit local CORS configuration, and introduces no secrets or remote feed operations |
| Maintainable separation | PASS | Backend service/store responsibilities and frontend component/service responsibilities remain distinct |
| Test/quality gates | PASS | The design includes focused backend and bUnit test scope plus API/CORS integration validation |
| Operational clarity | PASS | Port, API base URL, CORS origin, startup, and test commands are explicit |

All unresolved technical choices were resolved in `research.md`; no Phase 0 clarification remains.

## Complexity Tracking

No constitution violations require justification.
