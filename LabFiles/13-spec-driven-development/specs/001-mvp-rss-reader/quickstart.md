# Quickstart: MVP RSS Reader

## Purpose

Validate the MVP end-to-end: add a feed URL through the Blazor UI and confirm that the URL appears in the subscription list.

## Prerequisites

- A current .NET SDK that supports ASP.NET Core Web API and Blazor WebAssembly
- A browser available for local development
- The backend and frontend projects created according to the implementation plan

## Expected Configuration

- Backend: `http://localhost:5151`
- Frontend: `http://localhost:5213`
- Frontend API base URL: `http://localhost:5151/api/`
- Backend CORS origin: `http://localhost:5213`

## Start the Application

1. Start the backend API project.
2. Confirm the backend listens on `http://localhost:5151`.
3. Start the Blazor WebAssembly frontend project.
4. Open `http://localhost:5213` in a browser.

## Validate the MVP

### Scenario 1: Add the first subscription

1. Confirm the subscription list is empty.
2. Enter a valid RSS or Atom feed URL in the input.
3. Submit the URL.
4. Confirm the URL appears in the subscription list without a page reload.

### Scenario 2: Add multiple subscriptions

1. Enter a second valid feed URL.
2. Submit it.
3. Confirm both URLs appear in the list.

### Scenario 3: Reject invalid values

1. Submit an empty value.
2. Submit a blank value containing only whitespace.
3. Submit a malformed value such as `not-a-url`.
4. Submit a non-HTTP(S) value such as `ftp://example.com/feed.xml`.
5. Confirm that the subscription list does not change and that an error message is shown.

### Scenario 4: Verify in-memory behavior

1. Stop the backend process.
2. Restart the backend.
3. Reload the frontend.
4. Confirm the subscription list starts empty.

## Runtime Checks

- The frontend loads without browser console connection errors.
- The frontend API configuration points to the backend port.
- The backend CORS policy allows the frontend origin.
- The frontend has only one root route.
- No feed content is fetched or parsed.
- Empty, blank, malformed, and non-HTTP(S) values are rejected.
- No subscription is persisted across backend restarts.

## API Validation

The contract in [contracts/subscriptions.openapi.yaml](./contracts/subscriptions.openapi.yaml) defines the expected `GET /api/subscriptions` and `POST /api/subscriptions` behavior.
