# Recipe Finder Test Strategy

## Purpose

This document defines the initial quality approach for the Recipe Finder MVP described in [specs/001-recipe-search/spec.md](../../specs/001-recipe-search/spec.md), [specs/001-recipe-search/plan.md](../../specs/001-recipe-search/plan.md), [specs/001-recipe-search/tasks.md](../../specs/001-recipe-search/tasks.md), and [docs/knowledge/ui-ux.md](../knowledge/ui-ux.md).

This is a planning artifact only. No tests recorded here have been executed.

## Scope

In scope:
- Ingredient search against the curated local JSON catalog
- Deterministic ingredient normalization and recipe ranking
- Search-result match data and result limits
- Recipe detail view
- Favorites add/remove and browser-local restoration after refresh
- Visual states: cover, open search page, result cards, detail view, favorites view
- Desktop and mobile layouts
- Keyboard accessibility and reduced-motion behavior

Out of scope:
- Runtime AI or LLM integration
- Authentication or user accounts
- Database persistence or EF Core
- External recipe APIs
- Performance/load testing beyond planned validation of the stated local response target

## Quality Objectives

- Confirm every functional requirement FR-001 through FR-012 has planned validation coverage.
- Confirm service logic remains deterministic, isolated, and independent of external services.
- Confirm the UI preserves the cookbook metaphor across all five required visual states.
- Confirm browser-local favorites persistence behaves correctly without server-side state.
- Confirm accessibility-critical behavior for keyboard use, focus visibility, semantics, and motion reduction is planned for validation.

## Test Levels

### Unit tests

Target the pure or near-pure service layer first.

Planned coverage:
- `IngredientNormalizer` input trimming, case normalization, duplicate removal, token parsing
- `RecipeMatchingService` matched/missing ingredient calculation, stable ordering, unknown ingredient handling, top-three cap, empty-input behavior
- `RecipeCatalogService` catalog load and validation guards
- `FavoritesService` add, remove, idempotency, restore, and pre-render-safe behavior

### Integration and component validation

Target the Blazor page-state coordination and view transitions.

Planned coverage:
- `Home.razor` flow from cover to search to results to detail to favorites
- Interaction between search state, services, and favorites persistence
- Correct empty-state rendering for blank or unknown searches

### Manual system validation

Target UI fidelity and responsive/accessibility expectations that are best validated visually.

Planned coverage:
- All five visual states defined in [docs/knowledge/ui-ux.md](../knowledge/ui-ux.md)
- Desktop two-page layout and mobile single-column layout
- Keyboard navigation through primary actions
- Reduced-motion behavior when the browser reports `prefers-reduced-motion: reduce`

## Test Approach by Requirement Area

| Area | Primary validation | Secondary validation |
| --- | --- | --- |
| Search input handling | Unit tests for normalization and empty input | Manual UI verification of blank-search behavior |
| Ranking and scoring | Unit tests for deterministic ordering and top-3 limit | Manual result review from known inputs |
| Result content | Unit tests for matched/missing calculations | UI checks on result cards |
| Recipe detail flow | Manual and component-level validation | Traceability review against contracts |
| Favorites persistence | Unit tests for storage semantics | Manual refresh verification |
| Visual design and responsiveness | Manual UI review | Traceability to state-specific components |
| Accessibility | Manual keyboard and motion checks | Source review for semantic elements |

## Entry Criteria

- Approved feature artifacts exist:
  - [specs/001-recipe-search/spec.md](../../specs/001-recipe-search/spec.md)
  - [specs/001-recipe-search/plan.md](../../specs/001-recipe-search/plan.md)
  - [specs/001-recipe-search/tasks.md](../../specs/001-recipe-search/tasks.md)
- Implementation has produced the planned Blazor web project and xUnit test project.
- Curated recipe catalog and service interfaces exist.

## Exit Criteria

The feature is ready for QC sign-off when all of the following are true:
- All planned unit tests for service behavior pass.
- Manual validation confirms all five visual states render correctly.
- Desktop and mobile layout checks pass.
- Keyboard accessibility checks pass for primary user flows.
- Reduced-motion behavior is confirmed or an approved gap is recorded.
- Traceability matrix links requirements to implementation and test evidence.

## Test Data Strategy

Primary deterministic search inputs:
- `eggs, garlic, butter`
- ` tomato , GARLIC, tomato , onion `
- `dragonfruit, unicorn horn`
- blank input
- duplicate-heavy input such as `eggs, Eggs, EGGS, butter`

Catalog assumptions:
- The catalog contains the eight recipes named in [specs/001-recipe-search/contracts/recipes-json-schema.md](../../specs/001-recipe-search/contracts/recipes-json-schema.md).
- Test cases use only catalog recipes and never assume runtime-generated recipes.

## Environments

Planned validation targets:
- Desktop browser on a standard local development environment
- Mobile responsive viewport in browser developer tools
- Browser environment with local storage enabled
- Browser environment with reduced-motion preference enabled for accessibility validation

## Risks and Special Attention Areas

- Empty-search behavior is partially underspecified across artifacts. Test cases below lock the expected validation target to graceful handling with no crash and no positive results.
- Stable ordering must remain deterministic when scores tie.
- Favorites persistence must tolerate page refresh without server-side state.
- Motion-heavy page transitions may conflict with accessibility expectations if reduced-motion handling is omitted.

## Non-Execution Note

This document defines intended coverage only. It does not record execution results, pass/fail outcomes, or evidence.
