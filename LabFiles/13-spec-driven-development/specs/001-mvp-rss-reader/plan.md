# Implementation Plan: MVP RSS Reader

**Branch**: `001-mvp-rss-reader` | **Date**: 2026-12-21 | **Spec**: [spec.md](./spec.md)

## Summary

Build a minimal single-user RSS/Atom subscription manager with an ASP.NET Core Web API backend and a Blazor WebAssembly frontend. The MVP allows a user to submit a feed URL, validates that it is a non-empty absolute HTTP(S) URL, stores subscriptions in memory, and immediately displays the current session's subscription list. Feed fetching, parsing, persistence, removal, and feed-format verification are excluded.

## Technical Context

**Language/Version**: C# with the current .NET SDK supported by the project environment

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, built-in .NET HTTP client support

**Storage**: In-memory list for the lifetime of the backend process

**Testing**: xUnit for unit and integration tests; browser-based manual validation for the UI

**Target Platform**: Cross-platform local development on Windows, macOS, or Linux

**Project Type**: Web application with separate frontend and backend projects

**Performance Goals**: Immediate local UI update after submission; no network or feed-processing latency in the MVP

**Constraints**:

- No feed fetching or parsing
- URL syntax validation only; no feed verification or malformed-feed handling
- No persistence across application restarts
- No external services or database
- Keep the UI simple and functional
- Backend and frontend run on separate localhost ports

**Scale/Scope**: One local user, a small session-scoped subscription list, two MVP user journeys

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

No project constitution is present in this lab workspace, so there are no project-specific constitutional gates to evaluate. The plan follows the stakeholder constraints: minimal scope, in-memory storage, no feed operations, simple UI, and incremental architecture.

**Phase 0 result**: PASS — the stakeholder documents provide the required decisions and no unresolved technical clarification remains.

**Phase 1 result**: PASS — the design preserves the MVP scope and introduces no persistence, feed operations, or production-only capabilities.

## Project Structure

### Documentation (this feature)

```text
specs/001-mvp-rss-reader/
├── plan.md              # This implementation plan
├── research.md          # Phase 0 decisions and alternatives
├── data-model.md        # Phase 1 subscription model
├── quickstart.md        # End-to-end validation guide
├── contracts/
│   └── subscriptions.openapi.yaml
└── spec.md              # Feature specification
```

### Source Code (repository root)

```text
backend/
└── RSSFeedReader.Api/
    ├── Program.cs
    ├── Properties/
    │   └── launchSettings.json
    └── RSSFeedReader.Api.csproj

frontend/
└── RSSFeedReader.UI/
    ├── Layout/
    │   └── NavMenu.razor
    ├── Pages/
    │   └── Subscriptions.razor
    ├── Services/
    │   └── SubscriptionService.cs
    ├── wwwroot/
    │   └── appsettings.json
    ├── Program.cs
    └── RSSFeedReader.UI.csproj

tests/
├── integration/
└── unit/
```

**Structure Decision**: Use a two-project web application structure because the stakeholder stack explicitly separates an ASP.NET Core Web API backend from a Blazor WebAssembly frontend. Keep API and UI responsibilities separated while avoiding additional projects or infrastructure for the MVP.

## Architecture

### Backend

- Expose a small subscription API.
- Keep subscriptions in a process-local in-memory collection.
- Return the current collection for list requests.
- Validate submitted URLs as absolute HTTP(S) URIs, then add valid URLs to the collection without fetching or parsing their content.
- Configure CORS for the frontend's configured localhost origin.

### Frontend

- Provide a root subscription page with a URL input and add button.
- Validate the URL in the UI and call the backend API to add a valid URL.
- Refresh the displayed list after a successful add.
- Display a simple empty state when no subscriptions exist.
- Read the API base URL from `wwwroot/appsettings.json`.

### Runtime configuration

- Backend default port: `http://localhost:5151`
- Frontend default port: `http://localhost:5213`
- Frontend API base URL: `http://localhost:5151/api/`
- CORS must allow `http://localhost:5213`

## Implementation Sequence

1. Create the backend Web API project and configure the localhost port and CORS.
2. Add the in-memory subscription collection and API endpoints.
3. Create the Blazor WebAssembly project and remove template demo pages.
4. Verify that only the MVP root page remains and that no ambiguous routes exist.
5. Configure the frontend API base URL and HTTP client.
6. Implement the subscription input, add action, and list display.
7. Run backend and frontend validation, then exercise the add-and-list flow.

## Complexity Tracking

No constitution violations or additional complexity are required for this MVP. The plan intentionally avoids repository abstractions, database layers, feed parsing, background services, and production-grade error handling.
