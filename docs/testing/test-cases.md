# Recipe Finder Test Cases

## Purpose

This document defines the initial test cases for Recipe Finder. Execution status for all cases is `Not Run`.

## Legend

- Type: `UNIT`, `INTEGRATION`, or `MANUAL`
- Priority: `P1` blocks MVP acceptance, `P2` supports release confidence
- Status: `Not Run` for every case in this initial draft

## Test Cases

| ID | Type | Priority | Requirement(s) | Title | Status |
| --- | --- | --- | --- | --- | --- |
| TC-UNIT-001 | UNIT | P1 | FR-002 | Empty search input returns no normalized ingredients | Not Run |
| TC-UNIT-002 | UNIT | P1 | FR-002 | Input trimming and case-insensitive normalization | Not Run |
| TC-UNIT-003 | UNIT | P1 | FR-002 | Duplicate ingredient removal after normalization | Not Run |
| TC-UNIT-004 | UNIT | P1 | FR-003, FR-004 | Matched and missing ingredient calculation is correct | Not Run |
| TC-UNIT-005 | UNIT | P1 | FR-003 | Stable score ordering is deterministic for ties | Not Run |
| TC-UNIT-006 | UNIT | P1 | FR-003 | Maximum of three results is enforced | Not Run |
| TC-UNIT-007 | UNIT | P1 | FR-003, FR-011 | Unknown ingredients return no positive matches and no error | Not Run |
| TC-UNIT-008 | UNIT | P1 | FR-008 | Favorites service restores saved IDs after refresh-equivalent reload | Not Run |
| TC-UNIT-009 | UNIT | P1 | FR-007, FR-008 | Favorites add/remove behavior is idempotent and persistent | Not Run |
| TC-MAN-001 | MANUAL | P1 | FR-001, FR-010 | Closed book cover renders and opens | Not Run |
| TC-MAN-002 | MANUAL | P1 | FR-002 | Empty search UI is handled gracefully | Not Run |
| TC-MAN-003 | MANUAL | P1 | FR-002, FR-003, FR-004, SC-001 | Search returns ranked results with full match data | Not Run |
| TC-MAN-004 | MANUAL | P1 | FR-006, FR-009 | Recipe detail view opens and returns to results | Not Run |
| TC-MAN-005 | MANUAL | P1 | FR-007 | Add and remove favorite from visible recipe state | Not Run |
| TC-MAN-006 | MANUAL | P1 | FR-008, SC-003 | Favorite restoration after browser refresh | Not Run |
| TC-MAN-007 | MANUAL | P1 | FR-010, SC-005 | All five visual states render correctly | Not Run |
| TC-MAN-008 | MANUAL | P1 | FR-010, SC-005 | Desktop layout preserves two-page composition | Not Run |
| TC-MAN-009 | MANUAL | P1 | FR-010, SC-005 | Mobile layout preserves single-column usability | Not Run |
| TC-MAN-010 | MANUAL | P2 | FR-010 | Keyboard accessibility for primary flow | Not Run |
| TC-MAN-011 | MANUAL | P2 | FR-010 | Reduced-motion behavior suppresses non-essential animation | Not Run |

---

## Detailed Cases

### TC-UNIT-001 — Empty search input returns no normalized ingredients

- Requirement(s): FR-002
- Preconditions: `IngredientNormalizer` is available.
- Steps:
1. Pass an empty string to `ParseAndNormalize`.
2. Pass a whitespace-only string to `ParseAndNormalize`.
- Expected:
1. Both calls return an empty collection.
2. No exception is thrown.
3. Output contains no blank tokens.

### TC-UNIT-002 — Input trimming and case-insensitive normalization

- Requirement(s): FR-002
- Preconditions: `IngredientNormalizer` is available.
- Steps:
1. Pass ` tomato , GARLIC , Butter ` to `ParseAndNormalize`.
- Expected:
1. Output tokens are trimmed.
2. Output is lowercase normalized.
3. Matching logic can treat the resulting tokens case-insensitively.

### TC-UNIT-003 — Duplicate ingredient removal after normalization

- Requirement(s): FR-002
- Preconditions: `IngredientNormalizer` is available.
- Steps:
1. Pass `eggs, Eggs, EGGS, butter, butter` to `ParseAndNormalize`.
- Expected:
1. Result contains one normalized `egg` token and one `butter` token.
2. No duplicates remain after normalization.

### TC-UNIT-004 — Matched and missing ingredient calculation is correct

- Requirement(s): FR-003, FR-004
- Preconditions: Curated catalog contains a known recipe with a stable ingredient list.
- Steps:
1. Submit a `SearchInput` containing a subset of a known recipe's normalized ingredients.
2. Invoke `IRecipeMatchingService.Search`.
- Expected:
1. The returned `RecipeMatchResult` lists present recipe ingredients under matched ingredients.
2. The remaining required recipe ingredients appear under missing ingredients.
3. Match percentage equals `floor(matched * 100 / recipe ingredient count)`.

### TC-UNIT-005 — Stable score ordering is deterministic for ties

- Requirement(s): FR-003
- Preconditions: At least two recipes can produce the same overlap score for the chosen input.
- Steps:
1. Create a `SearchInput` that ties two or more recipes on score.
2. Invoke `Search` multiple times with the same input.
- Expected:
1. Result ordering is identical across invocations.
2. Tie ordering follows the catalog order defined in the JSON source.

### TC-UNIT-006 — Maximum of three results is enforced

- Requirement(s): FR-003
- Preconditions: The catalog contains more than three recipes with non-zero matches for a chosen input.
- Steps:
1. Invoke `Search` with an input that matches at least four recipes.
- Expected:
1. Exactly the top three ranked results are returned.
2. Lower-ranked positive matches are excluded.

### TC-UNIT-007 — Unknown ingredients return no positive matches and no error

- Requirement(s): FR-003, FR-011
- Preconditions: `RecipeMatchingService` is available.
- Steps:
1. Invoke `Search` with tokens such as `dragonfruit, unicorn horn` that are absent from the curated catalog.
- Expected:
1. The service returns an empty result set.
2. No exception is thrown.
3. No recipe outside the curated catalog is introduced.

### TC-UNIT-008 — Favorites service restores saved IDs after refresh-equivalent reload

- Requirement(s): FR-008
- Preconditions: `FavoritesService` can read and write the `recipefinder.favorites` local storage key through a test double.
- Steps:
1. Persist one or more recipe IDs.
2. Recreate the service using the same underlying storage state.
3. Call `GetFavoriteIdsAsync`.
- Expected:
1. The previously saved IDs are returned.
2. Ordering and duplication remain stable according to stored data rules.

### TC-UNIT-009 — Favorites add/remove behavior is idempotent and persistent

- Requirement(s): FR-007, FR-008
- Preconditions: `FavoritesService` is available with local storage test double.
- Steps:
1. Add a recipe ID once.
2. Add the same recipe ID again.
3. Remove the recipe ID.
4. Remove the same recipe ID again.
- Expected:
1. The stored favorite set contains no duplicates.
2. Repeated remove operations do not throw errors.
3. Visible favorite state can be derived consistently from the stored IDs.

### TC-MAN-001 — Closed book cover renders and opens

- Requirement(s): FR-001, FR-010
- Preconditions: Application is running in a desktop browser.
- Steps:
1. Open the root page.
2. Inspect the initial state.
3. Activate the cover with mouse and keyboard.
- Expected:
1. The closed book cover is centered on a wooden-table background.
2. The cover shows the cookbook title and primary open action.
3. Activating the cover opens the recipe-book experience with a deliberate transition.

### TC-MAN-002 — Empty search UI is handled gracefully

- Requirement(s): FR-002
- Preconditions: The book is open to the search state.
- Steps:
1. Leave the ingredient input blank.
2. Attempt to submit the search using button click.
3. Attempt to submit using keyboard.
- Expected:
1. The UI does not crash or navigate incorrectly.
2. No positive result cards are shown.
3. The application either prevents submission or shows a benign empty-state response.
4. Behavior is consistent with the service-level empty-input rule.

### TC-MAN-003 — Search returns ranked results with full match data

- Requirement(s): FR-002, FR-003, FR-004, SC-001
- Preconditions: The curated catalog is loaded.
- Steps:
1. Search for `eggs, garlic, butter`.
2. Review the returned cards.
- Expected:
1. No more than three results appear.
2. Results are ordered from strongest to weakest match.
3. Each card shows matched ingredients, missing ingredients, match percentage, cooking time, and deterministic explanation text.
4. The interaction completes within the stated local response goal.

### TC-MAN-004 — Recipe detail view opens and returns to results

- Requirement(s): FR-006, FR-009
- Preconditions: At least one result card is visible.
- Steps:
1. Open a result via the view action.
2. Review the detail panel.
3. Use the back action.
- Expected:
1. The detail view shows the full recipe content.
2. A clear back route returns the user to the prior results state.

### TC-MAN-005 — Add and remove favorite from visible recipe state

- Requirement(s): FR-007
- Preconditions: At least one result or detail view is visible.
- Steps:
1. Toggle the favorite action on.
2. Observe the UI state.
3. Toggle the favorite action off.
- Expected:
1. Favorite state updates immediately when added.
2. Favorite state updates immediately when removed.
3. The heart indicator reflects the current state without page reload.

### TC-MAN-006 — Favorite restoration after browser refresh

- Requirement(s): FR-008, SC-003
- Preconditions: At least one recipe has been favorited.
- Steps:
1. Refresh the browser.
2. Navigate to the favorites view.
- Expected:
1. The saved recipe remains present.
2. The restored state comes from browser-local persistence only.

### TC-MAN-007 — All five visual states render correctly

- Requirement(s): FR-010, SC-005
- Preconditions: Application is running.
- Steps:
1. Observe the closed cover state.
2. Open the search state.
3. Execute a search to reveal result cards.
4. Open a recipe detail view.
5. Open the favorites view.
- Expected:
1. All five states are reachable.
2. Each state maintains the cookbook visual language.
3. No state appears as an unstyled placeholder or broken layout.

### TC-MAN-008 — Desktop layout preserves two-page composition

- Requirement(s): FR-010, SC-005
- Preconditions: Desktop viewport.
- Steps:
1. Open the application on a standard desktop viewport.
2. Navigate through search and results.
- Expected:
1. The book occupies roughly 70% to 85% of viewport width.
2. The spread remains centered.
3. Left and right content areas stay readable and visually balanced.

### TC-MAN-009 — Mobile layout preserves single-column usability

- Requirement(s): FR-010, SC-005
- Preconditions: Mobile viewport such as 375x812.
- Steps:
1. Open the application in a narrow viewport.
2. Navigate through search, results, detail, and favorites.
- Expected:
1. Layout collapses to a usable single-column flow.
2. No horizontal scrolling blocks the primary journey.
3. Primary actions remain reachable and readable.

### TC-MAN-010 — Keyboard accessibility for primary flow

- Requirement(s): FR-010
- Preconditions: Application is running in a browser.
- Steps:
1. Use keyboard-only navigation from cover open through search, results, detail, and favorites.
2. Observe focus movement and visible focus styling.
3. Activate primary actions with keyboard.
- Expected:
1. All primary actions are keyboard-focusable.
2. Focus order is logical.
3. Focus remains visible throughout the flow.
4. No critical action depends on pointer hover only.

### TC-MAN-011 — Reduced-motion behavior suppresses non-essential animation

- Requirement(s): FR-010
- Preconditions: Browser or OS motion preference is set to reduced motion.
- Steps:
1. Launch the app with reduced-motion preference enabled.
2. Open the book and navigate between major states.
- Expected:
1. Non-essential transition motion is reduced or removed.
2. The application remains understandable and functional.
3. If motion reduction is not yet implemented, record a defect or approved gap before release.
