# Quickstart Validation Guide: Recipe Search

**Feature**: 001-recipe-search
**Date**: 2026-08-13
**Related**: [plan.md](plan.md), [data-model.md](data-model.md), [contracts/](contracts/)

This guide documents how to build, run, and validate the feature end-to-end. It is the definitive check before any DEV → QC handoff.

---

## Prerequisites

| Requirement | Version | Verify |
|-------------|---------|--------|
| .NET SDK | 10.0+ | `dotnet --version` |
| Git | any | `git --version` |

No database, no external service, no API key required.

---

## Repository Layout (after implementation)

```
RecipeFinder.sln
src/RecipeFinder.Web/          # Blazor Web App
tests/RecipeFinder.Tests/      # xUnit tests
```

---

## Setup

```bash
# Clone and restore
cd /home/tuongtran/RecipeFinder
dotnet restore RecipeFinder.sln
```

---

## Build Gate

```bash
dotnet build RecipeFinder.sln --configuration Release --no-restore
```

**Expected outcome**: `Build succeeded. 0 Error(s). 0 Warning(s).`

Build must be green before running tests or the application.

---

## Automated Test Gate

```bash
dotnet test RecipeFinder.sln --configuration Release --no-build --logger "console;verbosity=normal"
```

**Expected outcome**: All tests pass. No skipped tests unless explicitly marked `[Skip]` with a documented reason.

**What is covered**:

| Test class | What is validated |
|------------|------------------|
| `IngredientNormalizerTests` | Lowercase, trim, quantity stripping, plural map, special characters, empty input |
| `RecipeMatchingServiceTests` | Score = 0 exclusion, partial match, full match, top-3 cap, tie-breaking, empty input |
| `RecipeCatalogServiceTests` | JSON deserialization of all 8 recipes, startup validation guards |
| `FavoritesServiceTests` | Add, remove, toggle idempotency, pre-render guard (no unhandled exception on SSR) |

---

## Run the Application

```bash
dotnet run --project src/RecipeFinder.Web --configuration Release
```

The console will print the local URL, typically `https://localhost:5001` or `http://localhost:5000`.

Open the URL in a browser.

---

## End-to-End Validation Scenarios

Run these manually after the automated test gate passes.

### Scenario 1 — Book cover opens (FR-001)

**Steps**:
1. Navigate to the app root URL.
2. Confirm the closed recipe-book cover is centered on a wood-texture background.
3. Click or tap the cover / "Tap to Open" CTA.

**Expected**: The book opens with an animation. The search panel appears on the left page. The right page shows an empty state or placeholder.

---

### Scenario 2 — Ingredient search returns ranked results (FR-002, FR-003, FR-004, SC-001, SC-002)

**Steps**:
1. With the book open, type `eggs, garlic, butter` in the ingredient input.
2. Click "Search".

**Expected**:
- Up to three recipe cards appear on the right page.
- Cards are ordered by match percentage (highest first).
- Each card shows: recipe title, matched ingredients, missing ingredients, match percentage, cooking time, and a one-line explanation.
- Total time from click to results is under 10 seconds.

**Verify ranking**: `Spaghetti Carbonara` (contains eggs), `Banana Pancakes` (contains eggs and butter), and/or `Lemon Garlic Salmon` (contains garlic and butter) should appear. Order depends on overlap count against the eight-recipe catalog.

---

### Scenario 3 — No match returns a graceful empty state (edge case)

**Steps**:
1. Type `dragonfruit, unicorn horn` and click "Search".

**Expected**: The right page shows an empty state message (e.g., "No matching recipes found"). No error or crash.

---

### Scenario 4 — Blank input is handled (edge case)

**Steps**:
1. Leave the input field blank and click "Search".

**Expected**: No search is submitted (button disabled or handled gracefully). No results appear. No error.

---

### Scenario 5 — Recipe detail view and back navigation (FR-006, FR-009)

**Steps**:
1. Run a search that returns at least one result.
2. Click "View Recipe" on any result card.

**Expected**: The detail view opens showing full ingredient list, preparation steps, cooking time, and a back action.

3. Click the back action.

**Expected**: The results list is restored.

---

### Scenario 6 — Add and remove a favorite (FR-007)

**Steps**:
1. Run a search, get results.
2. Click the heart icon on a recipe card.

**Expected**: Heart turns filled/red immediately. The recipe is saved.

3. Click the heart icon again on the same card.

**Expected**: Heart reverts. The recipe is removed from favorites immediately.

---

### Scenario 7 — Favorites persist across refresh (FR-008, SC-003)

**Steps**:
1. Add at least one recipe to favorites.
2. Hard-refresh the browser page (Ctrl+Shift+R or Cmd+Shift+R).
3. Navigate to the Favorites view within the book.

**Expected**: The previously saved recipe is still listed in Favorites. No data loss.

---

### Scenario 8 — Responsive layout (FR-010, SC-005, User Story 3)

**Steps**:
1. Open browser DevTools and switch to a mobile viewport (e.g., 375 × 812).
2. Navigate through cover → search → results → detail.

**Expected**: The layout collapses to a single-page view. All controls remain reachable. No horizontal scrollbar on the main content. Text is readable.

---

## Traceability Cross-Check

Before marking the feature complete, verify each FR is covered:

| Requirement | Scenario | Notes |
|-------------|----------|-------|
| FR-001 (book cover & opening) | Scenario 1 | |
| FR-002 (ingredient search) | Scenario 2 | |
| FR-003 (top-3 ranking) | Scenario 2 | |
| FR-004 (match data on cards) | Scenario 2 | |
| FR-005 (curated catalog only, 6–8) | Automated tests (catalog load) | |
| FR-006 (recipe detail view) | Scenario 5 | |
| FR-007 (add/remove favorites) | Scenario 6 | |
| FR-008 (favorites across refresh) | Scenario 7 | |
| FR-009 (back from detail) | Scenario 5 | |
| FR-010 (visual requirements) | Scenario 1, 8 | Manual review against ui-ux.md |
| FR-011 (usable without AI) | All scenarios — no AI dependency in architecture | |
| FR-012 (small .NET app, simple arch) | Build output — 1 web project, 1 test project | |
