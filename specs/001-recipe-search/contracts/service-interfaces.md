# Contract: Service Interfaces

**Feature**: 001-recipe-search
**Date**: 2026-08-13
**Related**: [data-model.md](../data-model.md), [research.md](../research.md)

These interfaces define the boundaries between the Blazor presentation layer and the business logic layer. Components depend only on these contracts; implementations are injected via DI.

---

## IRecipeCatalogService

```csharp
// Services/IRecipeCatalogService.cs
public interface IRecipeCatalogService
{
    /// <summary>
    /// Returns the full curated recipe catalog (6–8 items).
    /// The catalog is immutable after startup. The returned list is safe to cache by callers.
    /// </summary>
    IReadOnlyList<Recipe> GetAll();

    /// <summary>
    /// Returns the recipe with the given ID, or null if not found.
    /// </summary>
    Recipe? GetById(string id);
}
```

**DI Registration**: Singleton
**Implementation**: `RecipeCatalogService` — reads `wwwroot/data/recipes.json` via `IWebHostEnvironment`, deserializes once, stores in a private `IReadOnlyList<Recipe>`.

---

## IIngredientNormalizer

```csharp
// Services/IIngredientNormalizer.cs
public interface IIngredientNormalizer
{
    /// <summary>
    /// Normalizes a single raw ingredient string to a canonical lowercase form
    /// suitable for set-based matching.
    /// </summary>
    /// <remarks>
    /// Transformations applied: lowercase → trim → strip leading quantities/units →
    /// strip articles → apply plural map → strip non-alphabetic characters.
    /// </remarks>
    string Normalize(string rawIngredient);

    /// <summary>
    /// Parses a comma-separated ingredient list and returns the normalized, deduplicated tokens.
    /// Empty and whitespace-only tokens are discarded.
    /// </summary>
    IReadOnlyList<string> ParseAndNormalize(string commaSeparatedInput);
}
```

**DI Registration**: Singleton (stateless, thread-safe)
**Implementation**: `IngredientNormalizer`

---

## IRecipeMatchingService

```csharp
// Services/IRecipeMatchingService.cs
public interface IRecipeMatchingService
{
    /// <summary>
    /// Searches the catalog for recipes that match the given search input.
    /// Returns up to 3 results ordered by match percentage descending.
    /// Recipes with 0% match are excluded.
    /// Ties are broken by original catalog order (stable sort).
    /// </summary>
    IReadOnlyList<RecipeMatchResult> Search(SearchInput input);
}
```

**DI Registration**: Singleton (depends only on IRecipeCatalogService and IIngredientNormalizer — both singleton)
**Implementation**: `RecipeMatchingService`

---

## IFavoritesService

```csharp
// Services/IFavoritesService.cs
public interface IFavoritesService
{
    /// <summary>
    /// Returns all currently saved favorite recipe IDs.
    /// Returns an empty list if localStorage is unavailable (e.g., during SSR pre-render).
    /// </summary>
    Task<IReadOnlyList<string>> GetFavoriteIdsAsync();

    /// <summary>
    /// Returns true if the given recipe ID is in the favorites list.
    /// </summary>
    Task<bool> IsFavoriteAsync(string recipeId);

    /// <summary>
    /// Adds the recipe ID to favorites. No-op if already present.
    /// </summary>
    Task AddFavoriteAsync(string recipeId);

    /// <summary>
    /// Removes the recipe ID from favorites. No-op if not present.
    /// </summary>
    Task RemoveFavoriteAsync(string recipeId);

    /// <summary>
    /// Toggles the favorite state for the given recipe ID.
    /// Returns the new favorite state (true = now a favorite).
    /// </summary>
    Task<bool> ToggleFavoriteAsync(string recipeId);
}
```

**DI Registration**: Scoped (per Blazor circuit; owns an `IJSRuntime` reference)
**Implementation**: `FavoritesService`
**Pre-render guard**: All async methods catch `InvalidOperationException` and return safe defaults during SSR phase.

---

## DI Registration Summary

| Service | Lifetime | Interface | Implementation |
|---------|----------|-----------|----------------|
| RecipeCatalogService | Singleton | IRecipeCatalogService | RecipeCatalogService |
| IngredientNormalizer | Singleton | IIngredientNormalizer | IngredientNormalizer |
| RecipeMatchingService | Singleton | IRecipeMatchingService | RecipeMatchingService |
| FavoritesService | Scoped | IFavoritesService | FavoritesService |
| SearchState | Scoped | — (concrete class) | SearchState |

Registrations live in `Program.cs`.
