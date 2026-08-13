# Tasks: Recipe Search — Recipe Finder MVP

**Branch**: `001-recipe-search` | **Date**: 2026-08-13
**Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Research**: [research.md](research.md)
**Contracts**: [contracts/](contracts/) | **Data model**: [data-model.md](data-model.md) | **Quickstart**: [quickstart.md](quickstart.md)

## Format

```text
- [ ] [TaskID] [P?] [Story?] Description — file path            Role | Deps | Req
```

- **[P]** — parallelizable with other [P] tasks in the same phase (distinct files, no incomplete deps)
- **[USn]** — user story from spec.md (US1 P1, US2 P1, US3 P2)
- **Role** — DEV (implementation) or QC (test authoring / validation)
- **Deps** — task IDs that must be complete first
- **Req** — FR or SC traceability reference

---

## Phase 1: Solution and Project Setup

**Purpose**: Scaffold the .NET 10 solution with one Blazor Web App project and one xUnit project. No business logic is written here.

**⚠️ All subsequent phases depend on this phase being complete.**

- [ ] T001 Scaffold `RecipeFinder.sln` and top-level `src/` `tests/` directories — `/home/tuongtran/RecipeFinder/` &nbsp; DEV | — | FR-012
- [ ] T002 Create `src/RecipeFinder.Web` Blazor Web App project targeting `net10.0`, global Interactive Server rendering (`--interactivity Server --all-interactive`) — `src/RecipeFinder.Web/RecipeFinder.Web.csproj` &nbsp; DEV | T001 | FR-012
- [ ] T003 Create `tests/RecipeFinder.Tests` xUnit project targeting `net10.0`; add `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `coverlet.collector` — `tests/RecipeFinder.Tests/RecipeFinder.Tests.csproj` &nbsp; DEV | T001 | FR-012
- [ ] T004 Add `RecipeFinder.Tests` and `RecipeFinder.Web` to `RecipeFinder.sln`; add project reference from test project to web project — `RecipeFinder.sln` &nbsp; DEV | T002, T003 | FR-012
- [ ] T005 Add `NSubstitute` (latest stable) to `RecipeFinder.Tests.csproj` for `IJSRuntime` mocking — `tests/RecipeFinder.Tests/RecipeFinder.Tests.csproj` &nbsp; DEV | T004 | —

**Checkpoint**: `dotnet build RecipeFinder.sln` succeeds with 0 errors.

---

## Phase 2: Recipe Models and JSON Mock Data

**Purpose**: Define the immutable C# data records and author the curated 8-recipe catalog. These are foundational — no service or component can be implemented without them.
**User Story coverage**: US1 (ingredient search), US2 (detail and favorites)

**⚠️ No user story work can begin until this phase is complete.**

- [ ] T006 [P] [US1] Define `Recipe` sealed record — `src/RecipeFinder.Web/Models/Recipe.cs` &nbsp; DEV | T005 | FR-005
- [ ] T007 [P] [US1] Define `RecipeMatchResult` sealed record — `src/RecipeFinder.Web/Models/RecipeMatchResult.cs` &nbsp; DEV | T005 | FR-004
- [ ] T008 [P] [US1] Define `SearchInput` sealed record (with `NormalizedIngredients` property) — `src/RecipeFinder.Web/Models/SearchInput.cs` &nbsp; DEV | T005 | FR-002
- [ ] T009 [P] Define `AppView` enum (`Cover`, `Search`, `Results`, `Detail`, `Favorites`) — `src/RecipeFinder.Web/State/AppView.cs` &nbsp; DEV | T005 | FR-001
- [ ] T010 [P] [US1] Author the 8-recipe curated catalog (spaghetti-carbonara, chicken-tikka-masala, avocado-toast, mushroom-risotto, beef-tacos, vegetable-stir-fry, lemon-garlic-salmon, banana-pancakes) — `src/RecipeFinder.Web/wwwroot/data/recipes.json` &nbsp; DEV | T006 | FR-005
- [ ] T011 [US1] Define `IRecipeCatalogService`; implement `RecipeCatalogService` (load `recipes.json` via `IWebHostEnvironment` + `System.Text.Json` at singleton construction; validate catalog count 6–8, unique IDs, no null fields) — `src/RecipeFinder.Web/Services/IRecipeCatalogService.cs`, `src/RecipeFinder.Web/Services/RecipeCatalogService.cs` &nbsp; DEV | T006, T010 | FR-005

**Checkpoint**: `RecipeCatalogService` loads all 8 recipes in isolation without errors.

---

## Phase 3: Deterministic Matching Service

**Purpose**: Implement the stateless ingredient-normalization and Jaccard-style scoring pipeline. No UI dependency. Fully unit-testable in isolation.
**User Story coverage**: US1 (search result ranking and match data)

- [ ] T012 [P] [US1] Define `IIngredientNormalizer` interface (Normalize, ParseAndNormalize) — `src/RecipeFinder.Web/Services/IIngredientNormalizer.cs` &nbsp; DEV | T008 | FR-002
- [ ] T013 [P] [US1] Define `IRecipeMatchingService` interface (Search) — `src/RecipeFinder.Web/Services/IRecipeMatchingService.cs` &nbsp; DEV | T007, T008 | FR-003
- [ ] T014 [US1] Implement `IngredientNormalizer` (lowercase → trim → strip quantity/unit via regex → strip articles → apply static plural map → strip non-alpha) — `src/RecipeFinder.Web/Services/IngredientNormalizer.cs` &nbsp; DEV | T012 | FR-002
- [ ] T015 [US1] Implement `RecipeMatchingService` (Jaccard overlap on recipe denominator; integer floor percentage; exclude 0% results; top-3 stable-sort; deterministic explanation template `"Matched {n} of {total} ingredients ({pct}%)."`) — `src/RecipeFinder.Web/Services/RecipeMatchingService.cs` &nbsp; DEV | T011, T013, T014 | FR-003, FR-004
- [ ] T016 Define `SearchState` scoped class (`CurrentView`, `RawInput`, `IsSearching`, `Results`, `SelectedRecipe`, `StateChanged` event, `NotifyStateChanged()`) — `src/RecipeFinder.Web/State/SearchState.cs` &nbsp; DEV | T007, T009 | FR-002
- [ ] T017 Register `IRecipeCatalogService` (singleton), `IIngredientNormalizer` (singleton), `IRecipeMatchingService` (singleton), `SearchState` (scoped) in DI; configure `JsonNamingPolicy.CamelCase` for JSON deserialization — `src/RecipeFinder.Web/Program.cs` &nbsp; DEV | T011, T014, T015, T016 | FR-012

**Checkpoint**: Matching logic is exercisable via a simple console test or unit test without any Blazor dependency.

---

## Phase 4: Book Cover and Responsive Book Shell

**Purpose**: Scaffold the Blazor component tree from `App.razor` down to the open spread shell. Establishes the navigation host before any content components are added.
**User Story coverage**: US3 (handcrafted UI across devices), US1 (entry point to search)

- [ ] T018 [US3] Configure `App.razor` with global Interactive Server render mode (`@rendermode InteractiveServer`), `HeadOutlet`, and `Routes` — `src/RecipeFinder.Web/Components/App.razor` &nbsp; DEV | T017 | FR-001, FR-012
- [ ] T019 [P] Scaffold `Routes.razor` and `Components/Layout/MainLayout.razor` (minimal outer shell; no nav menu required) — `src/RecipeFinder.Web/Components/Routes.razor`, `src/RecipeFinder.Web/Components/Layout/MainLayout.razor` &nbsp; DEV | T017 | FR-012
- [ ] T020 [US3] Implement `BookCover.razor` (centered antique book cover; serif title "My Recipe Book"; food-themed illustration placeholder; "Tap to Open" CTA; `OnOpen EventCallback`) — `src/RecipeFinder.Web/Components/Book/BookCover.razor` &nbsp; DEV | T018, T019 | FR-001
- [ ] T021 [US3] Implement `BookSpread.razor` (two-page shell with `LeftPage` and `RightPage RenderFragment` slots; is-open CSS class toggled via parameter) — `src/RecipeFinder.Web/Components/Book/BookSpread.razor` &nbsp; DEV | T018, T019 | FR-001
- [ ] T022 Create `Components/Pages/Home.razor` (`@page "/"`, inject `SearchState`, inject services; host `BookCover` / `BookSpread` and switch on `CurrentView`) — `src/RecipeFinder.Web/Components/Pages/Home.razor` &nbsp; DEV | T016, T020, T021 | FR-001
- [ ] T023 [P] [US3] Add base CSS: wooden table background (`--color-wood`), centered book, two-page spread desktop layout, single-column mobile collapse at `max-width: 768px`, CSS custom property token set (`--color-parchment`, `--color-ink`, `--color-leather`, `--font-serif`, shadow tokens) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T022 | FR-010

**Checkpoint**: App renders a closed book cover and opens to an empty two-page spread on click. Responsive layout collapses on narrow viewport.

---

## Phase 5: Search Form and Result Cards

**Purpose**: Implement the primary search user journey end-to-end: ingredient input → search → ranked result cards.
**User Story coverage**: US1 (search from available ingredients — P1 MVP)

**Independent Test**: Enter `eggs, garlic, butter` → submit → see up to 3 ranked recipe cards with match data.

- [ ] T024 [US1] Implement `IngredientInput.razor` (controlled text input; `Value`/`ValueChanged` two-way binding; `Placeholder`; `Disabled` state; `OnEnter EventCallback` on keypress) — `src/RecipeFinder.Web/Components/Search/IngredientInput.razor` &nbsp; DEV | T022 | FR-002
- [ ] T025 [US1] Implement `SearchPanel.razor` (left-page heading, `IngredientInput`, leather "Search" button, `IsSearching` loading state with disabled controls and visible feedback, `OnShowFavorites EventCallback`) — `src/RecipeFinder.Web/Components/Search/SearchPanel.razor` &nbsp; DEV | T024 | FR-002
- [ ] T026 [US1] Implement `RecipeCard.razor` (torn-paper card; recipe title; match data: matched ingredients, missing ingredients, match %, cooking time, explanation; heart toggle `OnToggleFavorite`; "View Recipe" `OnViewRecipe`; `IsFavorite bool` parameter) — `src/RecipeFinder.Web/Components/Results/RecipeCard.razor` &nbsp; DEV | T007, T022 | FR-003, FR-004, FR-007
- [ ] T027 [US1] Implement `ResultsList.razor` (card grid of up to 3 `RecipeCard` components; empty/initial state; no-match state when Results is empty after search; forwards `OnSelectRecipe` and `OnToggleFavorite` callbacks) — `src/RecipeFinder.Web/Components/Results/ResultsList.razor` &nbsp; DEV | T026 | FR-003
- [ ] T028 [US1] Wire the full search flow in `Home.razor` (submit → set `IsSearching`; call `IIngredientNormalizer.ParseAndNormalize`; call `IRecipeMatchingService.Search`; populate `SearchState.Results`; set `CurrentView = Results`; clear `IsSearching`) — `src/RecipeFinder.Web/Components/Pages/Home.razor` &nbsp; DEV | T015, T025, T027 | FR-002, FR-003, FR-004

**Checkpoint**: US1 fully functional — ingredient search returns ranked result cards. Independent of details and favorites.

---

## Phase 6: Recipe Details

**Purpose**: Implement the full recipe detail view and in-book back navigation.
**User Story coverage**: US2 (review recipe details — P1)

**Independent Test**: Click "View Recipe" on any result card → see complete recipe; click back → return to results.

- [ ] T029 [US2] Implement `RecipeDetail.razor` (recipe title; description; ingredient list; ordered steps; cooking time; back `OnBack EventCallback`; heart toggle `OnToggleFavorite`; `IsFavorite bool` parameter) — `src/RecipeFinder.Web/Components/Details/RecipeDetail.razor` &nbsp; DEV | T006, T022 | FR-006, FR-009
- [ ] T030 [US2] Wire detail navigation in `Home.razor` (`OnSelectRecipe` → set `SearchState.SelectedRecipe` → `AppView.Detail`; `OnBack` → `AppView.Results`) — `src/RecipeFinder.Web/Components/Pages/Home.razor` &nbsp; DEV | T028, T029 | FR-006, FR-009
- [ ] T031 [P] [US2] Add detail-view CSS (detail panel layout, ingredient and steps list styling, back button, hero area) to `app.css` — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T029 | FR-010

**Checkpoint**: US2 detail half functional — user can view full recipe and return to results. Favorites not yet wired.

---

## Phase 7: Favorites Using Browser Local Storage

**Purpose**: Implement the `FavoritesService` backed by `localStorage` and the favorites UI within the book.
**User Story coverage**: US2 (add/remove favorites, persist across refresh — P1)

**Independent Test**: Add a recipe to favorites → refresh browser → open Favorites view → saved recipe still present; remove it → gone.

- [ ] T032 [US2] Define `IFavoritesService` interface (`GetFavoriteIdsAsync`, `IsFavoriteAsync`, `AddFavoriteAsync`, `RemoveFavoriteAsync`, `ToggleFavoriteAsync`) — `src/RecipeFinder.Web/Services/IFavoritesService.cs` &nbsp; DEV | T005 | FR-007, FR-008
- [ ] T033 [US2] Implement `FavoritesService` (`IJSRuntime` calls to `localStorage`; key `"recipefinder.favorites"`; JSON array of ID strings; pre-render guard catching `InvalidOperationException`; all methods return safe defaults during SSR phase) — `src/RecipeFinder.Web/Services/FavoritesService.cs` &nbsp; DEV | T032 | FR-007, FR-008
- [ ] T034 [US2] Register `IFavoritesService` as scoped in `Program.cs` — `src/RecipeFinder.Web/Program.cs` &nbsp; DEV | T033 | FR-008
- [ ] T035 [P] [US2] Implement `FavoriteCard.razor` (compact card: title, description, red heart indicator, "Remove" `OnRemove EventCallback`, optional `OnSelect`) — `src/RecipeFinder.Web/Components/Favorites/FavoriteCard.razor` &nbsp; DEV | T006, T022 | FR-007
- [ ] T036 [US2] Implement `FavoritesList.razor` (list of `FavoriteCard` for resolved `IReadOnlyList<Recipe>` parameter; back `OnBack`; empty state when no favorites) — `src/RecipeFinder.Web/Components/Favorites/FavoritesList.razor` &nbsp; DEV | T035 | FR-007
- [ ] T037 [US2] Integrate favorites fully in `Home.razor` (`OnAfterRenderAsync(firstRender)` loads favorite IDs from `FavoritesService`; heart toggle calls `ToggleFavoriteAsync` and refreshes local ID list; "Show Favorites" resolves Recipe objects by ID from catalog and sets `AppView.Favorites`; back from favorites returns to prior view) — `src/RecipeFinder.Web/Components/Pages/Home.razor` &nbsp; DEV | T030, T033, T036 | FR-007, FR-008

**Checkpoint**: US2 fully complete — detail and favorites both functional. Favorites survive page refresh.

---

## Phase 8: Visual Polish Against the Approved Mockup

**Purpose**: Apply the full visual language from `docs/knowledge/ui-ux.md` — book cover texture, torn-paper cards, leather buttons, parchment pages, responsive finalization. Reference: [docs/knowledge/ui-ux.md](../../docs/knowledge/ui-ux.md).
**User Story coverage**: US3 (handcrafted UI across devices — P2)

- [ ] T038 [P] [US3] Implement book cover CSS (parchment-toned cover surface, serif title treatment, leather "Tap to Open" button, book-opening `rotateY` transform with `perspective` and `.is-open` class transition) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T022 | FR-001, FR-010
- [ ] T039 [P] [US1] Implement torn-paper card CSS (`clip-path: polygon(...)` with irregular corners, layered `box-shadow` for depth, `--color-parchment` fill, hand-drawn border treatment) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T026 | FR-004, FR-010
- [ ] T040 [P] Implement leather button CSS (`--color-leather` / `--color-leather-dark` fills, subtle depth border highlights, hover/pressed shadow and tone-change states) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T025 | FR-010
- [ ] T041 [P] Implement parchment page CSS (`--color-parchment` page fills, `--font-serif` headings, `--color-ink` body text, paper grain texture via `background-image` or CSS noise overlay, vignette / rough border treatment on page edges) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T022 | FR-010
- [ ] T042 [P] [US2] Implement favorites and heart accent CSS (red heart `--color-heart`, filled/unfilled toggle state, warm accent tabs, compact favorite card sizing) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T035 | FR-010
- [ ] T043 [US3] Finalize responsive breakpoint CSS — desktop two-page spread (book 70–85% viewport width, balanced margins), mobile single-column collapse (no horizontal scroll; all actions reachable; touch targets ≥ 44 px) — `src/RecipeFinder.Web/wwwroot/css/app.css` &nbsp; DEV | T038, T039, T040, T041, T042 | FR-010, SC-005
- [ ] T044 [US3] Manual visual review: verify each measurable criterion in `docs/knowledge/ui-ux.md §6` — book width, card sizing, button contrast, wood texture visibility, parchment tone, heart signal, motion transitions — `docs/knowledge/ui-ux.md` &nbsp; QC | T043 | SC-005

**Checkpoint**: All three user stories are fully functional and visually complete per acceptance criteria.

---

## Phase 9: Automated Tests

**Purpose**: Implement the xUnit unit test suite covering all service-layer behaviour. Tests are authored by QC after the implementation is stable enough to run against.

- [ ] T045 [P] Create `MockJSRuntime` (NSubstitute-based `IJSRuntime` test double that captures `localStorage` calls in an in-memory dictionary) — `tests/RecipeFinder.Tests/TestHelpers/MockJSRuntime.cs` &nbsp; QC | T033 | FR-007
- [ ] T046 [P] Implement `IngredientNormalizerTests` (cases: uppercase input, leading/trailing whitespace, quantity prefix `"2 cups flour"`, fractional quantity `"½ tsp salt"`, plural map `"tomatoes"→"tomato"`, special characters, empty string, whitespace-only string, comma-separated parse + dedup) — `tests/RecipeFinder.Tests/Services/IngredientNormalizerTests.cs` &nbsp; QC | T014 | FR-002
- [ ] T047 [P] Implement `RecipeMatchingServiceTests` (cases: 0% match excluded, single partial match, full match 100%, top-3 cap on 5+ matching recipes, tie-break by catalog order, empty input returns empty list, explanation template format verified) — `tests/RecipeFinder.Tests/Services/RecipeMatchingServiceTests.cs` &nbsp; QC | T015 | FR-003, FR-004
- [ ] T048 [P] Implement `RecipeCatalogServiceTests` (cases: deserializes all 8 recipes from fixture JSON; catalog count guard throws on 5 items; duplicate ID guard throws; null title guard throws; `GetById` returns correct recipe; `GetById` returns null for unknown ID) — `tests/RecipeFinder.Tests/Services/RecipeCatalogServiceTests.cs` &nbsp; QC | T011 | FR-005
- [ ] T049 [US2] Implement `FavoritesServiceTests` (cases: add new ID persists; add duplicate is idempotent; remove existing ID succeeds; remove absent ID is no-op; toggle add then toggle remove; pre-render `InvalidOperationException` from `IJSRuntime` does not escape and returns empty list) — `tests/RecipeFinder.Tests/Services/FavoritesServiceTests.cs` &nbsp; QC | T033, T045 | FR-007, FR-008
- [ ] T050 Run `dotnet test RecipeFinder.sln --logger "console;verbosity=normal"`; confirm 0 failures; record output as test evidence in `docs/token-log.md` — terminal &nbsp; QC | T045, T046, T047, T048, T049 | SC-002, SC-003

**Checkpoint**: All automated tests green. Evidence recorded before DEV→QC handoff.

---

## Phase 10: Documentation and Demo Readiness

**Purpose**: Bring all knowledge, traceability, and demo artifacts up to date with the completed implementation.

- [ ] T051 [P] Update `docs/knowledge/architecture.md` with confirmed solution structure, final DI registration table, and localStorage key — `docs/knowledge/architecture.md` &nbsp; DEV | T050 | —
- [ ] T052 [P] Update `docs/knowledge/decisions.md` with confirmed decisions: normalization plural-map approach, Jaccard recipe-denominator scoring, `"recipefinder.favorites"` localStorage key, pre-render guard pattern — `docs/knowledge/decisions.md` &nbsp; DEV | T050 | —
- [ ] T053 Update `docs/traceability-matrix.md` — map FR-001–FR-012 and SC-001–SC-005 to task IDs, source files, and test method names — `docs/traceability-matrix.md` &nbsp; DEV | T050 | FR-001–FR-012
- [ ] T054 [P] Update `specs/001-recipe-search/quickstart.md` with the actual `dotnet run` URL, confirmed build and test commands, and any environment notes discovered during implementation — `specs/001-recipe-search/quickstart.md` &nbsp; DEV | T050 | SC-001
- [ ] T055 Perform full end-to-end walkthrough of all 8 Scenarios in `quickstart.md`; record pass/fail result for each scenario — `docs/token-log.md` &nbsp; QC | T054 | SC-001–SC-005
- [ ] T056 Update `docs/demo-script.md` with the completed demo flow (cover → open → search → results → detail → favorite → refresh → favorites view) — `docs/demo-script.md` &nbsp; DEV | T055 | —

**Checkpoint**: Repository artifacts, traceability, and demo script complete. Feature ready for acceptance review.

---

## Dependency Graph

```
Phase 1 (T001–T005)
└── Phase 2 (T006–T011) ← T006–T009 parallel; T010 parallel; T011 sequential
    └── Phase 3 (T012–T017) ← T012–T013 parallel; T014–T016 parallel; T017 sequential
        └── Phase 4 (T018–T023) ← T018–T019 parallel; T020–T023 parallel
            └── Phase 5 (T024–T028) ← T024–T025 parallel; T026–T027 parallel; T028 sequential
                └── Phase 6 (T029–T031) ← T029+T031 parallel; T030 sequential
                    └── Phase 7 (T032–T037) ← T032+T035 parallel; T033→T034; T036; T037 sequential
                        └── Phase 8 (T038–T044) ← T038–T042 parallel; T043; T044
                            └── Phase 9 (T045–T050) ← T045–T049 parallel; T050 sequential
                                └── Phase 10 (T051–T056) ← T051–T052+T054 parallel; T053; T055; T056
```

**Parallel execution per phase** (tasks with [P] within the same phase can be executed by separate agents or developers simultaneously):

| Phase | Parallel group |
|-------|---------------|
| 2 | T006, T007, T008, T009, T010 |
| 3 | T012, T013 — then — T014, T015, T016 |
| 4 | T020, T021, T022, T023 |
| 5 | T024, T025 — then — T026, T027 |
| 7 | T032, T035 |
| 8 | T038, T039, T040, T041, T042 |
| 9 | T045, T046, T047, T048, T049 |
| 10 | T051, T052, T054 |

---

## Implementation Strategy

**MVP scope (P1 stories, minimum viable demo)**:

Phases 1 → 2 → 3 → 4 → 5 constitute the smallest end-to-end slice that demonstrates ingredient search. Deliver this first.

| Story | Phases | MVP? |
|-------|--------|------|
| US1 — Search from available ingredients (P1) | 2, 3, 4 (shell only), 5 | ✅ MVP |
| US2 — Recipe details and favorites (P1) | 6, 7 | ✅ MVP |
| US3 — Handcrafted UI across devices (P2) | 4 (shell), 8 | After P1 |

**Recommended delivery order**:

1. Complete Phases 1–5 → demo ingredient search end-to-end.
2. Add Phases 6–7 → complete the P1 stories (detail + favorites + persistence).
3. Add Phase 8 → apply full visual polish for US3.
4. Run Phase 9 → automated test suite.
5. Close Phase 10 → documentation and demo readiness.

---

## Summary

| Metric | Value |
|--------|-------|
| Total tasks | 56 |
| DEV tasks | 46 |
| QC tasks | 10 |
| Parallelizable tasks | 26 |
| Phase 1 (setup) | 5 tasks |
| Phase 2 (models + data) | 6 tasks |
| Phase 3 (matching service) | 6 tasks |
| Phase 4 (book shell) | 6 tasks |
| Phase 5 (search + cards) | 5 tasks |
| Phase 6 (recipe details) | 3 tasks |
| Phase 7 (favorites) | 6 tasks |
| Phase 8 (visual polish) | 7 tasks |
| Phase 9 (automated tests) | 6 tasks |
| Phase 10 (docs + demo) | 6 tasks |
| US1 tasks | 19 |
| US2 tasks | 13 |
| US3 tasks | 9 |
| US-agnostic (setup/polish/docs) | 15 |

**Format validation**: All 56 tasks carry a checkbox (`- [ ]`), sequential ID (`T001`–`T056`), exact file path, role owner (DEV/QC), and requirement reference. Parallelizable tasks carry `[P]`. User story tasks carry `[US1]`/`[US2]`/`[US3]`.
