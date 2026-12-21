# Research: MVP RSS Reader

## Decision: ASP.NET Core Web API backend

**Rationale**: The stakeholder stack selects ASP.NET Core Web API for the backend. It provides a minimal cross-platform HTTP API and supports future persistence, feed fetching, and background processing without rewriting the application.

**Alternatives considered**:

- Blazor server-only: rejected because the selected architecture explicitly separates frontend and backend responsibilities.
- Static frontend with no backend: rejected because the stakeholder requirements assign API responsibilities to the backend.
- External hosted service: rejected because the MVP is local-only and must avoid external dependencies.

## Decision: Blazor WebAssembly frontend

**Rationale**: Blazor WebAssembly uses C#, runs cross-platform in the browser, and supports incremental feature growth. It is the stakeholder-selected frontend technology.

**Alternatives considered**:

- JavaScript frontend: rejected because it would not use the selected stack or shared C# ecosystem.
- Blazor Server: rejected because the stakeholder stack explicitly selects Blazor WebAssembly.

## Decision: Process-local in-memory subscription collection

**Rationale**: The MVP only needs to demonstrate adding and displaying subscriptions during one application session. A process-local collection is the simplest approach and satisfies the explicit no-persistence constraint.

**Alternatives considered**:

- SQLite or EF Core: rejected because persistence is explicitly out of scope.
- File-based storage: rejected because it adds persistence behavior the MVP does not need.
- Shared cache or database: rejected because it introduces external infrastructure.

## Decision: Simple API contract for add and list

**Rationale**: The frontend needs only two operations: submit a URL and retrieve the current list. A `POST` operation and a `GET` operation are sufficient and keep the MVP narrowly focused.

**Alternatives considered**:

- A single endpoint that both adds and returns the list: rejected because separate operations map more clearly to the two responsibilities and future API growth.
- GraphQL: rejected because the MVP has only two simple operations and does not need a query language.

## Decision: Validate URL syntax but do not perform feed operations

**Rationale**: The MVP must reject empty, blank, malformed, and non-HTTP(S) values without performing feed fetching or parsing. URL syntax validation keeps the UI and API safe while preserving the MVP's no-network scope.

**Alternatives considered**:

- Validate feed reachability or format: rejected because feed fetching and parsing are explicitly deferred.
- Fetch the feed to verify it: rejected because feed fetching is explicitly deferred.
- Parse RSS or Atom: rejected because parsing is explicitly deferred.

## Decision: Default localhost port coordination

**Rationale**: The stakeholder documents specify backend port `5151`, frontend port `5213`, frontend API configuration, and CORS coordination. Using these defaults makes local setup predictable and directly supports the documented validation checklist.

**Alternatives considered**:

- Dynamic port discovery: rejected because it adds configuration complexity and can make the frontend/backend relationship harder to verify.
- A reverse proxy: rejected because the MVP does not need a shared origin or additional infrastructure.

## Decision: Remove template demo pages before feature work

**Rationale**: Blazor templates include demo routes that can conflict with the MVP root page. Removing them during foundational setup prevents ambiguous route errors and keeps the UI focused on subscriptions.

**Alternatives considered**:

- Keep demo pages and add a new route: rejected because template root routes can conflict with the MVP page.
- Rename demo routes: rejected because it leaves unnecessary demo functionality and navigation.
