# Research: Recipe Search

**Phase**: 0 — Outline & Research
**Feature**: 001-recipe-search
**Date**: 2026-08-13

All items that were NEEDS CLARIFICATION in Technical Context have been resolved below.

---

## 1. Blazor Web App — Global Interactive Server Rendering (.NET 10)

**Decision**: Use `dotnet new blazorweb --interactivity Server --all-interactive` template targeting net10.0.

**Rationale**:
- Global Interactive Server mode sets `@rendermode InteractiveServer` once in `App.razor`, eliminating per-component render-mode annotations throughout the tree.
- Server-side rendering keeps secrets and catalog data on the server; no WASM download required.
- `IJSRuntime` is available on the server circuit after pre-render, which is required for localStorage access.

**Pre-render consideration**: Blazor Web Apps pre-render by default. The `FavoritesService` must guard against calling `IJSRuntime` during static pre-render (SSR phase). Use `IComponentRenderMode`/`RendererInfo.IsInteractive` check or the `OnAfterRenderAsync` lifecycle hook to defer localStorage calls until the circuit is established.

**Alternatives considered**:
- Blazor Server (classic): Deprecated template path in .NET 8+; the Web App template is the replacement.
- Blazor WASM: Would require a separate hosting project or a PWA setup; adds complexity without benefit for a single-user demo.

---

## 2. Local JSON Catalog Loading

**Decision**: Place `recipes.json` in `wwwroot/data/`. Load it at application startup via `IWebHostEnvironment.WebRootPath` + `System.Text.Json.JsonSerializer.DeserializeAsync`. Cache the result in a singleton `RecipeCatalogService`.

**Rationale**:
- `wwwroot` is the conventional home for static assets in ASP.NET Core.
- Loading at startup (via `IHostedService` or service constructor with `IWebHostEnvironment`) avoids repeated disk reads.
- `System.Text.Json` is inbox (.NET 10); no additional NuGet package needed.
- Singleton lifetime is appropriate because the catalog is immutable after startup.

**Alternatives considered**:
- Embedded resource: Works but complicates the development edit loop for recipe content.
- HttpClient fetch (WASM pattern): Not applicable to server-side rendering.
- EF Core in-memory: Explicitly excluded by constraints.

---

## 3. Ingredient Normalization Strategy

**Decision**: Implement a deterministic, pure-function `IngredientNormalizer` that applies these transformations in order:
1. Lowercase the entire string.
2. Trim leading/trailing whitespace.
3. Strip leading quantities and units (e.g., `"2 cups"`, `"1 tsp"`, `"a handful of"`) via a regex that removes leading digits, fractions (½ ¼ ¾), and a curated unit word list.
4. Strip common articles and prepositions (`"of"`, `"the"`, `"a"`, `"an"`).
5. Apply a minimal suffix-normalization map for common plurals: `tomatoes→tomato`, `onions→onion`, `eggs→egg`, `cloves→clove`, `potatoes→potato`, `leaves→leaf`, `peppers→pepper`. This is a static dictionary, not a stemmer.
6. Strip remaining non-alphabetic characters (hyphens, parentheses, etc.).

**Why a static map instead of a stemming library**: The catalog is small and fixed (6–8 recipes). A curated map is fully deterministic, has no third-party dependency, is trivially testable, and covers the expected ingredient vocabulary.

**Alternatives considered**:
- Levenshtein / fuzzy matching: Non-deterministic ranking in edge cases; harder to test.
- Humanizer or NLingua: Third-party packages add maintenance surface for a demo scope.

---

## 4. Recipe Matching and Scoring Algorithm

**Decision**: Jaccard-style overlap score using normalized ingredient sets.

```
score(recipe, input) = |normalizedRecipeIngredients ∩ normalizedInputIngredients|
                       ───────────────────────────────────────────────────────────
                              |normalizedRecipeIngredients|
```

- Score is expressed as an integer percentage (0–100), rounded down.
- Ties broken by: (1) recipe catalog order (stable sort preserves original JSON order for equal scores).
- Top 3 results returned; recipes with score = 0 are excluded.
- `MatchedIngredients` = intersection set (display as original recipe ingredient strings).
- `MissingIngredients` = recipe ingredients not in the input set (display as original).
- `Explanation` = deterministic template: `"Matched {n} of {total} ingredients ({pct}%)."` No stochastic text.

**Rationale**:
- Denominator is recipe ingredient count (not input count), so a recipe with few ingredients and all matched wins over a large recipe with the same raw overlap count.
- Fully deterministic; identical inputs always produce identical ranked output.

**Alternatives considered**:
- Cosine similarity with TF-IDF: Overkill for a fixed 6–8 recipe catalog.
- Matching on input count denominator: Favors large input lists over small inputs; not the intended UX.

---

## 5. Browser localStorage Persistence for Favorites

**Decision**: Implement `FavoritesService` using `IJSRuntime.InvokeAsync` to call `localStorage.setItem`, `localStorage.getItem`, and `localStorage.removeItem`. Store a JSON array of recipe ID strings under the key `"recipefinder.favorites"`.

**Pre-render guard**: Wrap all `IJSRuntime` calls in a `try/catch` for `InvalidOperationException` (thrown during static SSR phase) and return safe defaults. Alternatively, initialize in `OnAfterRenderAsync(firstRender: true)`.

**Key**: `recipefinder.favorites` (namespaced to avoid collision with other apps on the same origin).

**Format**: `["recipe-001", "recipe-003"]` — a JSON array of string IDs.

**Alternatives considered**:
- `Blazored.LocalStorage` NuGet package: Avoids manual JS interop boilerplate, but adds an external dependency. Given the minimal requirements, raw `IJSRuntime` interop is simpler and has no maintenance surface.
- Cookie-based persistence: Requires HTTP round-trips and server-side reading; localStorage is appropriate for purely client-side state.
- Server-side session (in-memory): Lost on server restart and not portable across devices; out of scope.

---

## 6. Custom CSS Architecture

**Decision**: Single `wwwroot/css/app.css` file with CSS custom properties (variables) for the design token set. No framework, preprocessor, or build step.

**Token set (from ui-ux.md)**:

```css
:root {
  /* Palette */
  --color-wood:         #6b4423;
  --color-parchment:    #f5e9c9;
  --color-ink:          #2b1a0e;
  --color-leather:      #8b5e3c;
  --color-leather-dark: #5c3d1e;
  --color-heart:        #c0392b;
  --color-accent:       #d4a855;

  /* Typography */
  --font-serif:    'Georgia', 'Times New Roman', serif;
  --font-size-h1:  clamp(1.5rem, 3vw, 2.5rem);
  --font-size-h2:  clamp(1.2rem, 2vw, 1.75rem);
  --font-size-body: 1rem;

  /* Spacing */
  --space-xs: 0.25rem;
  --space-sm: 0.5rem;
  --space-md: 1rem;
  --space-lg: 2rem;
  --space-xl: 4rem;

  /* Shadows */
  --shadow-book:  0 8px 32px rgba(0,0,0,0.45), 0 2px 8px rgba(0,0,0,0.3);
  --shadow-card:  2px 4px 12px rgba(0,0,0,0.25);
}
```

**Structure within app.css**: Sections in order — CSS reset/base, custom properties, layout (book, spread, pages), components (cover, card, detail, favorites, search, buttons, input), utility classes, responsive breakpoints.

**Torn-paper card effect**: Achieved via `clip-path: polygon(...)` with slightly irregular corner coordinates, combined with `box-shadow` for layered depth.

**Book-opening transition**: CSS `transform: rotateY(...)` with `perspective` on the book container, triggered by toggling a `.is-open` class from Blazor.

**Alternatives considered**:
- Bootstrap: Explicitly excluded by constraints; would also fight the custom visual identity.
- Tailwind CDN: Excluded; adds a style framework that conflicts with the handcrafted aesthetic goal.
- CSS Modules / Blazor CSS isolation (.razor.css): Compatible with global app.css; component-scoped styles can be added per component file without a build tool change. Reserved for Phase 1 implementation decision.

---

## 7. xUnit Test Project — Service Unit Testing

**Decision**: Use xUnit with NSubstitute for mocking `IJSRuntime` in `FavoritesServiceTests`. Direct instantiation for pure functions (`IngredientNormalizer`, `RecipeMatchingService`).

**Rationale**: NSubstitute has a simpler API than Moq for async mock setup and is widely used in .NET testing. Pure service classes need no mocking framework at all — they take no external dependencies.

**Test coverage targets**:
- `IngredientNormalizerTests`: Unit tests for each normalization step (case, whitespace, quantity stripping, plural map, special characters).
- `RecipeMatchingServiceTests`: Score = 0 (no match), partial match, full match, tie-breaking, top-3 cap, empty input guard.
- `RecipeCatalogServiceTests`: Successful JSON deserialization from a test fixture file; null/missing file handling.
- `FavoritesServiceTests`: Add, remove, toggle idempotency, pre-render guard (no JSInterop exception escapes).

**Alternatives considered**:
- bUnit (Blazor component testing): Useful for component rendering tests in a later phase. Not required for service-layer unit tests.
- Moq: Equally valid; NSubstitute chosen for slightly cleaner async syntax.

---

## Resolution Summary

| Item | Status | Decision |
|------|--------|---------|
| Blazor render mode | ✅ Resolved | Global Interactive Server in App.razor |
| JSON loading mechanism | ✅ Resolved | IWebHostEnvironment + System.Text.Json singleton |
| Ingredient normalization approach | ✅ Resolved | Deterministic static-map normalizer (no stemmer) |
| Scoring algorithm | ✅ Resolved | Jaccard-style recipe-denominator overlap, integer pct |
| Favorites persistence | ✅ Resolved | IJSRuntime localStorage with pre-render guard |
| CSS architecture | ✅ Resolved | Single app.css with custom properties, no framework |
| Test tooling | ✅ Resolved | xUnit + NSubstitute; pure service classes tested directly |
