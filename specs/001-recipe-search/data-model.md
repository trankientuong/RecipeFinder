# Data Model: Recipe Search

**Phase**: 1 — Design & Contracts
**Feature**: 001-recipe-search
**Date**: 2026-08-13
**Research**: [research.md](research.md)

---

## Entities

### Recipe

The core catalog item. Loaded from `wwwroot/data/recipes.json` at startup and held in memory for the application lifetime. Immutable after load.

```csharp
// Models/Recipe.cs
public sealed record Recipe
{
    public required string Id                { get; init; }   // Unique slug, e.g. "spaghetti-carbonara"
    public required string Title             { get; init; }
    public required string Description      { get; init; }   // One-to-two sentence intro
    public required string[] Ingredients    { get; init; }   // As written in the catalog, e.g. "2 eggs"
    public required string[] Steps          { get; init; }   // Ordered preparation steps
    public required int CookingTimeMinutes  { get; init; }
    public required string Summary          { get; init; }   // Deterministic one-line explanation for result cards
}
```

**Validation rules (applied at load time)**:
- `Id` must be non-empty, unique across the catalog, URL-safe slug (lowercase alphanumeric + hyphens).
- `Title` must be non-empty.
- `Ingredients` must contain at least one element.
- `Steps` must contain at least one element.
- `CookingTimeMinutes` must be > 0.
- Catalog size: 6–8 records (enforced by a startup guard — throws `InvalidOperationException` if count < 6 or > 8).

---

### SearchInput

Represents one user search submission. Constructed from raw text; parsing and normalization are applied here.

```csharp
// Models/SearchInput.cs
public sealed record SearchInput
{
    public required string RawInput { get; init; }

    // Resolved by RecipeCatalogService/IngredientNormalizer at construction time
    public required IReadOnlyList<string> NormalizedIngredients { get; init; }

    public bool IsEmpty => NormalizedIngredients.Count == 0;
}
```

**Validation rules**:
- `RawInput` is trimmed but may be empty (empty input returns no results, not an error).
- Duplicate normalized ingredients are deduplicated before matching.
- Each token is a comma-delimited segment from `RawInput`.

---

### RecipeMatchResult

A ranked candidate produced by `RecipeMatchingService` for a given `SearchInput`.

```csharp
// Models/RecipeMatchResult.cs
public sealed record RecipeMatchResult
{
    public required Recipe Recipe                         { get; init; }
    public required IReadOnlyList<string> MatchedIngredients  { get; init; }  // original catalog strings
    public required IReadOnlyList<string> MissingIngredients { get; init; }  // original catalog strings
    public required int MatchPercentage                   { get; init; }  // 0–100, integer, floor
    public required string Explanation                    { get; init; }  // deterministic template string
}
```

**Derivation rules**:
- `MatchedIngredients` = recipe ingredients whose normalized form appears in the normalized input set.
- `MissingIngredients` = recipe ingredients whose normalized form does NOT appear in the normalized input set.
- `MatchPercentage` = `floor(MatchedIngredients.Count * 100 / Recipe.Ingredients.Length)`.
- `Explanation` = `$"Matched {n} of {total} ingredients ({pct}%)."` — no stochastic text.
- Results with `MatchPercentage == 0` are excluded from the result list.

---

### AppView (enum)

Controls which logical section of the book the user is viewing.

```csharp
// State/AppView.cs
public enum AppView
{
    Cover,      // Closed book cover
    Search,     // Open book — search panel visible, no results yet
    Results,    // Open book — search panel + result cards visible
    Detail,     // Open book — full recipe detail panel
    Favorites   // Open book — saved favorites list
}
```

---

### SearchState

Scoped service (one per Blazor circuit) that holds the mutable UI state. Components inject and observe this object; they do not own state themselves.

```csharp
// State/SearchState.cs
public sealed class SearchState
{
    public AppView CurrentView        { get; set; } = AppView.Cover;
    public string RawInput            { get; set; } = string.Empty;
    public bool IsSearching           { get; set; }
    public IReadOnlyList<RecipeMatchResult> Results { get; set; } = [];
    public Recipe? SelectedRecipe     { get; set; }

    public event Action? StateChanged;
    public void NotifyStateChanged() => StateChanged?.Invoke();
}
```

**Lifetime**: Scoped (Blazor circuit lifetime). Not persisted to server or browser.

---

## JSON Schema — recipes.json

Located at: `src/RecipeFinder.Web/wwwroot/data/recipes.json`

```jsonc
[
  {
    "id":                  "string — unique slug",
    "title":               "string",
    "description":         "string — one or two sentences",
    "ingredients":         ["string", "..."],   // 5–12 items, written as in a recipe book
    "steps":               ["string", "..."],   // ordered preparation steps
    "cookingTimeMinutes":  42,                  // positive integer
    "summary":             "string — one-line deterministic summary for result card"
  }
]
```

**Sample record** (illustrative; final content in `recipes.json`):

```json
{
  "id":                  "spaghetti-carbonara",
  "title":               "Spaghetti Carbonara",
  "description":         "A classic Roman pasta dish with eggs, cheese, and pancetta.",
  "ingredients":         ["200g spaghetti", "100g pancetta", "2 eggs", "50g pecorino romano", "black pepper"],
  "steps":               [
    "Boil spaghetti in salted water until al dente.",
    "Fry pancetta until crisp.",
    "Whisk eggs with grated pecorino and black pepper.",
    "Drain pasta, reserving pasta water. Combine with pancetta off heat.",
    "Add egg mixture, tossing quickly; add pasta water to loosen."
  ],
  "cookingTimeMinutes":  25,
  "summary":             "Rich Roman pasta — eggs, cheese, and pancetta."
}
```

---

## State Transitions

```
Cover
  └─[tap/click open]──► Search
                          └─[submit search]──► Results
                                                ├─[select recipe]──► Detail
                                                │                       └─[back]──► Results
                                                └─[open favorites]──► Favorites
                                                                         └─[back]──► Results / Search
```

The `AppView` enum models each node. `SearchState.CurrentView` is the single source of truth for navigation within the book. No router URL changes are required — all transitions are in-component state changes.

---

## Favorites Persistence Schema

**Storage**: `window.localStorage`
**Key**: `"recipefinder.favorites"`
**Format**: JSON array of recipe ID strings

```json
["spaghetti-carbonara", "chicken-tikka-masala"]
```

**Operations**:
- `GetFavoriteIdsAsync()` → deserialize; return empty list if key absent or JSON invalid.
- `AddFavoriteAsync(recipeId)` → read current list, append if not present, write back.
- `RemoveFavoriteAsync(recipeId)` → read current list, remove if present, write back.
- `IsFavoriteAsync(recipeId)` → read current list, return membership.
