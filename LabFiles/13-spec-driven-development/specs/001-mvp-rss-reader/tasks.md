# Tasks: MVP RSS Reader

**Input**: Design documents from `/specs/001-mvp-rss-reader/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: No test tasks are included because the feature specification does not explicitly request TDD or dedicated test tasks. Validation is handled by the quickstart and final runtime checks.

**Organization**: Tasks are grouped by user story to support independent delivery and validation where the feature boundaries allow.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel because it uses a different file and has no dependency on incomplete tasks.
- **[Story]**: Maps the task to a user story from `spec.md`.
- Every task includes an exact file path.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the two-project solution structure selected by the implementation plan.

- [x] T001 Create the repository-level solution and project folders for `backend/RSSFeedReader.Api/`, `frontend/RSSFeedReader.UI/`, and `tests/` per `plan.md`.
- [x] T002 [P] Create the ASP.NET Core Web API project in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`.
- [x] T003 [P] Create the Blazor WebAssembly project in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`.
- [x] T004 Add both projects to the repository solution file at `RSSFeedReader.sln`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Configure the shared backend/frontend runtime before any user story implementation begins.

**CRITICAL**: No user story work can begin until this phase is complete.

- [x] T005 [P] Configure the backend launch URL in `backend/RSSFeedReader.Api/Properties/launchSettings.json` to `http://localhost:5151`.
- [x] T006 [P] Configure the frontend launch URL in `frontend/RSSFeedReader.UI/Properties/launchSettings.json` to `http://localhost:5213`.
- [x] T007 [P] Configure the backend CORS policy in `backend/RSSFeedReader.Api/Program.cs` to allow `http://localhost:5213`.
- [x] T008 [P] Configure the frontend API base URL in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` as `http://localhost:5151/api/`.
- [x] T009 [P] Configure the frontend HTTP client in `frontend/RSSFeedReader.UI/Program.cs` to read `ApiBaseUrl` from configuration with the documented localhost fallback.
- [x] T010 [P] Remove template demo pages `Home.razor`, `Counter.razor`, and `Weather.razor` from `frontend/RSSFeedReader.UI/Pages/`.
- [x] T011 [P] Update `frontend/RSSFeedReader.UI/Layout/NavMenu.razor` to remove links to deleted demo pages and show only MVP navigation.
- [x] T012 [P] Verify that `frontend/RSSFeedReader.UI/Pages/` contains only MVP pages and that exactly one page uses `@page "/"`.
- [x] T013 Build `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` to verify foundational configuration and routing cleanup.

**Checkpoint**: Backend/frontend foundation is configured, template routes are removed, and both projects build.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) 🎯 MVP

**Goal**: Allow a user to submit a feed URL and add it to the current in-memory subscription list.

**Independent Test**: Start the application, submit one valid feed URL, and confirm that the URL is added and visible without reloading the page.

### Implementation for User Story 1

- [x] T014 [US1] Implement the process-local subscription collection in `backend/RSSFeedReader.Api/Program.cs` so it starts empty and lasts for the backend process lifetime.
- [x] T015 [US1] Implement `POST /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs` to trim and validate the submitted `Subscription.URL` value from `data-model.md`, append valid HTTP(S) URLs, and return the updated list without feed fetching or parsing.
- [x] T016 [P] [US1] Implement `SubscriptionService.AddAsync` in `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs` to validate absolute HTTP(S) URLs and POST valid URLs to `POST /api/subscriptions`.
- [x] T017 [P] [US1] Create the root subscription page in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` with a URL input, add button, and validation error message.
- [x] T018 [US1] Wire the add button in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` to `SubscriptionService.AddAsync` and refresh the displayed list after a successful add.
- [x] T019 [US1] Display the newly added URL in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` immediately after submission without a page reload.
- [x] T020 [US1] Verify the P1 add flow against acceptance scenarios 1-4 in `specs/001-mvp-rss-reader/spec.md`, including rejection of empty, blank, malformed, and non-HTTP(S) values.

**Checkpoint**: User Story 1 is complete and independently demonstrable as the MVP add-subscription flow.

---

## Phase 4: User Story 2 - Review the Subscription List (Priority: P2)

**Goal**: Display every subscription added during the current application session in a simple list.

**Independent Test**: Add one or more subscriptions, then confirm that every submitted URL is visible in the list and that the list is empty before any subscription exists.

**Dependency**: This story uses the in-memory collection and add flow established by User Story 1, but it has its own list retrieval and display behavior.

### Implementation for User Story 2

- [ ] T021 [US2] Implement `GET /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs` to return the current process-local subscription collection.
- [ ] T022 [P] [US2] Implement `SubscriptionService.GetAllAsync` in `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs` to retrieve `GET /api/subscriptions`.
- [ ] T023 [P] [US2] Load the current subscription list when `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` initializes.
- [ ] T024 [US2] Render each subscription URL in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` as a simple list.
- [ ] T025 [US2] Render an empty state in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` when the current collection contains no subscriptions.
- [ ] T026 [US2] Confirm that multiple added URLs remain visible in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` during the same backend process session.
- [ ] T027 [US2] Verify the P2 list flow against acceptance scenarios 1-3 in `specs/001-mvp-rss-reader/spec.md`.

**Checkpoint**: User Stories 1 and 2 are complete; the UI can add and review session-scoped subscriptions.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Final runtime and scope validation across both user stories.

- [ ] T028 [P] Verify frontend API configuration and backend CORS in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` and `backend/RSSFeedReader.Api/Program.cs`.
- [ ] T029 [P] Verify `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `frontend/RSSFeedReader.UI/Properties/launchSettings.json` start without errors on ports `5151` and `5213`.
- [ ] T030 [P] Verify the browser console has no connection errors while loading `http://localhost:5213` from `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.
- [ ] T031 Run the end-to-end validation scenarios in `specs/001-mvp-rss-reader/quickstart.md`.
- [ ] T032 [P] Verify in `specs/001-mvp-rss-reader/spec.md` that the MVP does not fetch or parse feed content, verify feed format, persist subscriptions, or expose removal behavior.
- [ ] T033 [P] Verify that restarting the backend clears the in-memory subscription list, as defined by `specs/001-mvp-rss-reader/data-model.md`.
- [ ] T034 [P] Review `specs/001-mvp-rss-reader/contracts/subscriptions.openapi.yaml` against the implemented `GET /api/subscriptions` and `POST /api/subscriptions` behavior.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies and can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion and blocks all user story work.
- **User Story 1 (Phase 3)**: Depends on the foundational phase.
- **User Story 2 (Phase 4)**: Depends on the foundational phase and uses the in-memory collection/add flow from User Story 1.
- **Polish (Phase 5)**: Depends on both user stories.

### User Story Dependencies

- **User Story 1 (P1)**: Can begin after foundational setup. It does not depend on User Story 2.
- **User Story 2 (P2)**: Uses the subscription collection established by User Story 1 and should be implemented after it in the MVP sequence.

### Within Each User Story

- Backend collection and endpoint work precedes frontend service and UI integration.
- Frontend service work precedes UI wiring.
- Story validation occurs after implementation.

### Parallel Opportunities

- T004 can run in parallel with other setup tasks after project creation.
- T028-T030 can run in parallel after both stories are complete.
- Backend and frontend project setup can proceed in parallel once the project folders exist.
- Within User Story 1, T016 and T017 can proceed in parallel after T014-T015 establish the API contract.
- Within User Story 2, T022 and T023 can proceed in parallel after T021 establishes the list endpoint.

---

## Parallel Example: User Story 1

```text
T016: Implement SubscriptionService.AddAsync in frontend/RSSFeedReader.UI/Services/SubscriptionService.cs
T017: Create the root subscription page in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
```

## Parallel Example: User Story 2

```text
T022: Implement SubscriptionService.GetAllAsync in frontend/RSSFeedReader.UI/Services/SubscriptionService.cs
T023: Load the current subscription list when frontend/RSSFeedReader.UI/Pages/Subscriptions.razor initializes
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Stop and validate the P1 add flow independently.
5. Demonstrate the MVP.

### Incremental Delivery

1. Complete Setup and Foundational.
2. Add User Story 1 and validate the add flow.
3. Add User Story 2 and validate list review.
4. Complete Polish and run the quickstart validation.

---

## Notes

- Tasks marked `[P]` use different files and have no dependency on incomplete tasks.
- User Story tasks must have `[US1]` or `[US2]` labels.
- Exact file paths are included for every task.
- The MVP intentionally avoids feed fetching, parsing, persistence, feed-format verification, and removal; it validates URL syntax only.
