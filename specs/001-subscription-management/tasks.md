# Tasks: MVP Subscription Management

**Input**: Design documents from `/specs/001-subscription-management/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [data-model.md](./data-model.md), [contracts/subscriptions-api.md](./contracts/subscriptions-api.md), [research.md](./research.md), [quickstart.md](./quickstart.md)

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the solution, application projects, test projects, and base project structure.

- [ ] T001 Create the solution file `RSSFeedReader.sln` at the repository root.
- [ ] T002 Create the ASP.NET Core Web API project `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` with the .NET 10 SDK.
- [ ] T003 [P] Create the Blazor WebAssembly project `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` with the .NET 10 SDK.
- [ ] T004 [P] Create the xUnit backend test project `tests/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`.
- [ ] T005 [P] Create the bUnit frontend test project `tests/RSSFeedReader.UI.Tests/RSSFeedReader.UI.Tests.csproj`.
- [ ] T006 Add all four projects to `RSSFeedReader.sln` and configure restore/build for the solution.
- [ ] T007 Create the planned source directories `backend/RSSFeedReader.Api/Models/`, `backend/RSSFeedReader.Api/Services/`, `frontend/RSSFeedReader.UI/Services/`, `frontend/RSSFeedReader.UI/Pages/`, and `frontend/RSSFeedReader.UI/Layout/`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish the shared backend, frontend configuration, and test infrastructure required by every user story.

**CRITICAL**: No user story implementation can begin until this phase is complete.

- [ ] T008 Configure backend listening on `http://localhost:5151` and frontend launch on `http://localhost:5213` in `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `frontend/RSSFeedReader.UI/Properties/launchSettings.json`.
- [ ] T009 Configure the frontend API base address in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` and load it through `frontend/RSSFeedReader.UI/Program.cs`.
- [ ] T010 Configure an explicit frontend CORS origin policy for `http://localhost:5213` in `backend/RSSFeedReader.Api/Program.cs`.
- [ ] T011 Implement the shared `Subscription` response model in `backend/RSSFeedReader.Api/Models/Subscription.cs`, satisfying `data-model.md` `Subscription.id` and `Subscription.url` required fields.
- [ ] T012 Implement the thread-safe in-memory subscription store service and normalized-key lookup in `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`, satisfying `data-model.md` `Subscription.normalizedKey` uniqueness and `Subscription.url` trimming rules.
- [ ] T013 Register the subscription store as a singleton and configure the ASP.NET Core JSON and routing baseline in `backend/RSSFeedReader.Api/Program.cs`.
- [ ] T014 Implement the frontend HTTP subscription service abstraction in `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs`.
- [ ] T015 Remove template demo routes and components and establish the `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/` baseline before MVP page implementation.

**Checkpoint**: Foundation ready - backend and frontend infrastructure is available for independent user stories.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: Let a user enter a feed URL, submit it, and receive inline empty or duplicate errors.

**Independent Test**: Start the app, submit an empty value and a duplicate value, then confirm a valid trimmed URL appears exactly once in the list.

### Tests for User Story 1

- [ ] T016 [P] [US1] Add xUnit tests for empty, whitespace-only, duplicate, and valid trimmed add behavior in `tests/RSSFeedReader.Api.Tests/SubscriptionStoreTests.cs`.
- [ ] T017 [P] [US1] Add API contract tests for `POST /api/subscriptions` 201, 400 empty, and 400 duplicate responses in `tests/RSSFeedReader.Api.Tests/SubscriptionsApiTests.cs`.
- [ ] T018 [P] [US1] Add bUnit tests for valid submission and inline empty/duplicate errors in `tests/RSSFeedReader.UI.Tests/SubscriptionsPageTests.cs`.

### Implementation for User Story 1

- [ ] T019 [US1] Implement `POST /api/subscriptions` with the add request model and contract responses in `backend/RSSFeedReader.Api/Program.cs`.
- [ ] T020 [US1] Implement empty and duplicate validation in `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs` using canonical rules for `data-model.md` `Subscription.url` and `Subscription.normalizedKey`.
- [ ] T021 [US1] Generate opaque subscription IDs and return the trimmed display URL from `backend/RSSFeedReader.Api/Models/Subscription.cs`, satisfying `data-model.md` `Subscription.id` and `Subscription.url`.
- [ ] T022 [US1] Add `POST` support to `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs` and deserialize API error responses.
- [ ] T023 [US1] Implement the add form and inline error presentation on `frontend/RSSFeedReader.UI/Pages/Home.razor`.
- [ ] T024 [US1] Clear the inline error after editing and update the main subscription view immediately after a successful add in `frontend/RSSFeedReader.UI/Pages/Home.razor`.

**Checkpoint**: User Story 1 is independently functional: valid, empty, duplicate, and trimmed submissions are handled correctly.

---

## Phase 4: User Story 2 - View the Subscription List (Priority: P1)

**Goal**: Display the complete current-session subscription list and a clear empty state.

**Independent Test**: Open the main page with no subscriptions and then add or seed one or more subscriptions and confirm every accepted URL is displayed.

### Tests for User Story 2

- [ ] T025 [P] [US2] Add xUnit tests for empty and complete session list responses from the in-memory store in `tests/RSSFeedReader.Api.Tests/SubscriptionStoreTests.cs`.
- [ ] T026 [P] [US2] Add API contract tests for `GET /api/subscriptions` and CORS behavior in `tests/RSSFeedReader.Api.Tests/SubscriptionsApiTests.cs`.
- [ ] T027 [P] [US2] Add bUnit tests for the initial empty state and complete list rendering in `tests/RSSFeedReader.UI.Tests/SubscriptionsPageTests.cs`.

### Implementation for User Story 2

- [ ] T028 [US2] Implement `GET /api/subscriptions` to return accepted subscriptions in `backend/RSSFeedReader.Api/Program.cs`.
- [ ] T029 [US2] Return a stable snapshot of `data-model.md` `Subscription.id` and `Subscription.url` values from the store in `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`.
- [ ] T030 [US2] Add `GET` support to `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs`.
- [ ] T031 [US2] Render the subscription list and a clearly labeled empty state on `frontend/RSSFeedReader.UI/Pages/Home.razor`.
- [ ] T032 [US2] Load current-session subscriptions when `frontend/RSSFeedReader.UI/Pages/Home.razor` initializes and refresh after successful additions.

**Checkpoint**: User Stories 1 and 2 are both independently functional and the subscription-management loop is complete.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Finish configuration consistency, documentation, build/test validation, and MVP scope checks.

- [ ] T033 [P] Add package references for xUnit and bUnit and any required test helpers to `tests/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj` and `tests/RSSFeedReader.UI.Tests/RSSFeedReader.UI.Tests.csproj`.
- [ ] T034 [P] Add test packages and project references only as needed to the backend/frontend application projects and solution.
- [ ] T035 Verify no accidental feed fetching, parsing, persistence, removal, editing, sorting, or filtering code was added across `backend/` and `frontend/`.
- [ ] T036 Run `dotnet restore RSSFeedReader.sln`, `dotnet build RSSFeedReader.sln`, and the complete solution test command.
- [ ] T037 Run the backend and frontend startup sequence from `specs/001-subscription-management/quickstart.md` and verify configured ports and CORS behavior.
- [ ] T038 Perform the API smoke test and manual add/view/duplicate/empty/restart scenarios documented in `specs/001-subscription-management/quickstart.md`.
- [ ] T039 Update `README.md` with the final build, startup, test, and MVP usage instructions.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories.
- **User Stories (Phase 3+)**: Depend on Foundational completion and may proceed in parallel after the foundation is stable.
- **Polish (Phase 5)**: Depends on completion of both user stories.

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Phase 2; no dependency on User Story 2.
- **User Story 2 (P1)**: Can start after Phase 2; uses the same Subscription model/store established for User Story 1 but should remain independently testable.

### Within Each User Story

- Tests are written and must fail before implementation.
- Store/model tasks come before endpoints.
- API implementation comes before frontend integration.
- Core implementation is complete before the story checkpoint.

---

## Parallel Execution Examples

### User Story 1

- Run T016 and T018 in parallel for store/API and UI test coverage.
- Run T019 and T022 in parallel after the shared store contract is complete.
- Run T023 and T024 as sequential edits to the same `frontend/RSSFeedReader.UI/Pages/Home.razor` file.

### User Story 2

- Run T025 and T027 in parallel for backend and frontend list tests.
- Run T028 and T030 in parallel for separate backend and frontend GET implementations.
- Run T031 and T032 as sequential edits to the same `frontend/RSSFeedReader.UI/Pages/Home.razor` file.

---

## Implementation Strategy

### MVP First (User Story 1)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Stop and validate add, trim, empty, and duplicate behavior independently.
5. Use the working User Story 1 increment as the MVP if delivery must be staged.

### Incremental Delivery

1. Complete Setup and Foundational to establish a buildable base.
2. Add User Story 1 and validate it independently.
3. Add User Story 2 and validate list rendering and empty state.
4. Finish configuration, scope, and quickstart validation.

### Parallel Team Strategy

1. Complete Setup and Foundational together.
2. After the foundation is ready:
   - Developer A: User Story 1 backend and frontend add behavior.
   - Developer B: User Story 2 backend and frontend list behavior.
3. Merge only after each story passes its independent test checkpoint.

---

## Notes

- `[P]` tasks operate on different files and have no dependency on incomplete tasks.
- `[US1]` and `[US2]` labels appear only in user story phases.
- Every task has a checkbox, sequential task ID, action, and file path.
- Constrained fields are cited explicitly to `data-model.md` using `Subscription.id`, `Subscription.url`, and `Subscription.normalizedKey`.
- Avoid vague implementation, duplicate test tasks, or adding deferred post-MVP capabilities.
