# Feature Specification: Recipe Search

**Feature Branch**: `001-recipe-search`

**Created**: 2026-08-13

**Status**: Draft

**Input**: User description: "Build a small Recipe Finder application using a curated mock recipe catalog. A user can enter available ingredients as a comma-separated list. The application searches the local recipe catalog and returns up to three recipes ranked by ingredient match. For every result, display: Matched ingredients, Missing ingredients, Match percentage, Cooking time, A short deterministic explanation. The user can: Open an interactive vintage recipe book, Search for matching recipes, View complete recipe details, Add and remove favorite recipes, Revisit favorites after refreshing the browser. The visual experience must follow: docs/knowledge/ui-ux.md. Use six to eight complete mock recipes. Out of scope: Runtime AI or LLM integration, Authentication, User accounts, Database persistence, External recipe APIs, Image upload, Nutrition calculation, Meal planning, Administration, Video playback"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Search from available ingredients (Priority: P1)
A user opens the interactive vintage recipe book and enters the ingredients they currently have, separated by commas. The system checks the curated local catalog and presents the top three matches ranked by ingredient overlap. This route delivers the product's core value and can be used independently as the first MVP slice.

**Why this priority**: The ingredient-search flow is the central user value. Without it, the app does not provide recipe discovery or recipe matching.

**Independent Test**: A user can enter a known ingredient list, submit the search, and receive up to three ranked recipe suggestions with clear match data.

**Acceptance Scenarios**:

1. **Given** the recipe book is open, **When** a user enters a comma-separated list of ingredients and submits the search, **Then** the app displays up to three recipes ordered by strongest ingredient match.
2. **Given** multiple recipes match the same ingredient list, **When** the search is submitted, **Then** the list is ranked by a consistent match logic and each result contains clearly labeled match data.

---

### User Story 2 - Review recipe details and favorite recipes (Priority: P1)
A user views a high-scoring recipe result, checks the complete recipe information, and decides whether to save it to favorites. This action helps the user plan a meal and keep recipes they are likely to use.

**Why this priority**: The detail and favorites flow completes the recipe decision loop and makes the app useful beyond initial search.

**Independent Test**: A user can open a recipe, see the complete details, add the recipe to favorites, and confirm the favorite persists after a page refresh.

**Acceptance Scenarios**:

1. **Given** a result is visible, **When** the user selects a recipe, **Then** the app shows the full recipe details and preserves the ability to return to the results view.
2. **Given** a recipe is not in favorites, **When** the user adds it to favorites, **Then** the recipe is saved in the favorite list and the visible favorite state updates immediately.
3. **Given** a recipe is already favorited, **When** the user removes it, **Then** the favorite is removed and the recipe no longer appears as saved after refresh.

---

### User Story 3 - Use the handcrafted UI across devices (Priority: P2)
A user accesses the app on desktop and mobile layouts. The interface remains usable and visually coherent while matching the recipe-book visual design defined in the UI requirements.

**Why this priority**: The baked-in visual experience is important to the product identity, but the defended value is still the recipe matching workflow.

**Independent Test**: A user can navigate the app on a narrow viewport and a desktop viewport without losing access to search, details, or favorites.

**Acceptance Scenarios**:

1. **Given** the app is viewed on a desktop display, **When** the book opens, **Then** the UI presents the intended two-page book layout and centered composition.
2. **Given** the app is viewed on a mobile viewport, **When** the user navigates the app, **Then** the layout collapses to a usable single-page experience without blocked controls.

---

### Edge Cases

- What happens when the user enters blank or whitespace-only ingredients?
- How does the system handle duplicate ingredients in the same search input?
- What happens when a recipe has no complete match but still contains partial overlap?
- How does the app behave when no recipe matches the ingredient list?
- What happens when a user adds the same favorite more than once?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST provide a vintage recipe-book entry experience with an initial closed-cover state and an interactive opening transition.
- **FR-002**: The system MUST allow a user to enter available ingredients as a comma-separated list and submit a search against the local curated catalog.
- **FR-003**: The system MUST rank matching recipes by ingredient overlap and display no more than three results in a single response.
- **FR-004**: Each result MUST show matched ingredients, missing ingredients, match percentage, cooking time, and a short deterministic explanation.
- **FR-005**: The system MUST use a curated catalog of six to eight complete mock recipes and MUST NOT recommend recipes outside that catalog.
- **FR-006**: The system MUST allow a user to open a recipe result and view the complete recipe details in a detail view.
- **FR-007**: The system MUST allow a user to add and remove favorite recipes, and the favorite state MUST update immediately in the UI.
- **FR-008**: The system MUST preserve favorite recipes across a browser refresh using browser-local persistence only.
- **FR-009**: The system MUST provide a clear route or interaction back to the search results from the recipe detail view.
- **FR-010**: The user interface MUST follow the visual requirements in [docs/knowledge/ui-ux.md](../knowledge/ui-ux.md), including the wooden table environment, antique book composition, parchment palette, torn-paper cards, leather buttons, and responsive book layout.
- **FR-011**: The system MUST remain fully usable when AI or external services are unavailable, including when no recommendation engine is active.
- **FR-012**: The system MUST be built as a small .NET application using a simple architecture suitable for a compact project scope.

### Key Entities *(include if feature involves data)*

- **Recipe**: A curated catalog item with a title, ingredient list, cooking time, method, and explanatory summary.
- **Search Input**: The comma-separated ingredient list entered by the user and normalized for matching.
- **Recipe Match Result**: A ranked recipe candidate derived from a search, including matched ingredients, missing ingredients, match percentage, and explanation.
- **Favorite**: A saved recipe reference retained locally in the browser so the user can revisit it after refresh.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can complete a recipe search and view the ranked result list in under 10 seconds on a standard local development environment.
- **SC-002**: At least 90% of valid ingredient searches produce a result list containing the top three strongest catalog matches ranked by ingredient overlap.
- **SC-003**: A user can open a recipe, add it to favorites, refresh the browser, and still find the saved recipe in the favorites view without error.
- **SC-004**: A user can complete the primary search-to-detail-to-favorite flow without relying on AI services or external APIs.
- **SC-005**: The implemented interface conforms to the visual acceptance criteria defined in [docs/knowledge/ui-ux.md](../knowledge/ui-ux.md) for composition, materials, spacing, and responsive behavior.

## Assumptions

- Users are searching with a reasonable set of available ingredients already in their kitchen.
- The application is a front-end prototype experience using a curated, local recipe catalog rather than a production recipe database.
- Favorites are retained in browser local storage or equivalent local persistence and are not synchronized across devices.
- Search ranking is deterministic based on ingredient overlap and not influenced by stochastic or AI-generated recommendations.
- The application is expected to run in a small .NET Blazor context and does not require multi-user or administrative support.
