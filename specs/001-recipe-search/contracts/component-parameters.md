# Contract: Blazor Component Parameters

**Feature**: 001-recipe-search
**Date**: 2026-08-13
**Related**: [service-interfaces.md](service-interfaces.md), [data-model.md](../data-model.md)

These parameter contracts define the public surface of the key Blazor presentation components. Components MUST NOT hold business logic; they delegate all computation to injected services and receive data via parameters.

---

## BookCover

**Path**: `Components/Book/BookCover.razor`
**Purpose**: Renders the closed recipe-book cover with title and "Tap to Open" CTA.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `OnOpen` | `EventCallback` | Yes | Raised when the user taps/clicks to open the book |

---

## BookSpread

**Path**: `Components/Book/BookSpread.razor`
**Purpose**: Shell for the open two-page book spread. Hosts the left-page and right-page content slots.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `LeftPage` | `RenderFragment` | Yes | Content for the left page (search panel) |
| `RightPage` | `RenderFragment` | Yes | Content for the right page (results, detail, favorites) |

---

## SearchPanel

**Path**: `Components/Search/SearchPanel.razor`
**Purpose**: Left-page search controls — heading, text input, submit button.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Value` | `string` | Yes | Current raw ingredient input text |
| `ValueChanged` | `EventCallback<string>` | Yes | Two-way binding callback for input changes |
| `OnSearch` | `EventCallback` | Yes | Raised when the user submits a search |
| `IsSearching` | `bool` | No | When true, disables controls and shows loading feedback. Default: false |
| `OnShowFavorites` | `EventCallback` | No | Raised when the user navigates to favorites |

---

## IngredientInput

**Path**: `Components/Search/IngredientInput.razor`
**Purpose**: Controlled text input with placeholder and validation feedback.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Value` | `string` | Yes | Bound input value |
| `ValueChanged` | `EventCallback<string>` | Yes | Change callback |
| `Placeholder` | `string` | No | Input placeholder text. Default: `"Enter ingredients…"` |
| `Disabled` | `bool` | No | Disables input when true. Default: false |
| `OnEnter` | `EventCallback` | No | Raised on Enter keypress |

---

## ResultsList

**Path**: `Components/Results/ResultsList.razor`
**Purpose**: Right-page panel showing the list of recipe match result cards, or an empty/no-match state.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Results` | `IReadOnlyList<RecipeMatchResult>` | Yes | Ordered list of search results (0–3 items) |
| `FavoriteIds` | `IReadOnlyList<string>` | Yes | Current set of favorite recipe IDs (for heart state) |
| `OnSelectRecipe` | `EventCallback<Recipe>` | Yes | Raised when the user clicks "View Recipe" |
| `OnToggleFavorite` | `EventCallback<string>` | Yes | Raised with the recipe ID when the heart is toggled |

---

## RecipeCard

**Path**: `Components/Results/RecipeCard.razor`
**Purpose**: Single torn-paper card for a recipe match result.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Result` | `RecipeMatchResult` | Yes | The match result to display |
| `IsFavorite` | `bool` | Yes | Whether the recipe is currently saved as a favorite |
| `OnViewRecipe` | `EventCallback` | Yes | Raised when "View Recipe" is clicked |
| `OnToggleFavorite` | `EventCallback` | Yes | Raised when the heart icon is clicked |

---

## RecipeDetail

**Path**: `Components/Details/RecipeDetail.razor`
**Purpose**: Full recipe detail view — ingredients list, steps, cooking time, and back navigation.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Recipe` | `Recipe` | Yes | The recipe to display in detail |
| `IsFavorite` | `bool` | Yes | Current favorite state |
| `OnBack` | `EventCallback` | Yes | Raised when the user clicks the back action |
| `OnToggleFavorite` | `EventCallback` | Yes | Raised when the heart is toggled in the detail view |

---

## FavoritesList

**Path**: `Components/Favorites/FavoritesList.razor`
**Purpose**: Favorites page within the open book showing all saved recipes.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Favorites` | `IReadOnlyList<Recipe>` | Yes | Resolved Recipe objects for current favorite IDs |
| `OnRemove` | `EventCallback<string>` | Yes | Raised with recipe ID when "Remove" is clicked |
| `OnBack` | `EventCallback` | Yes | Raised when the user navigates back |
| `OnSelectRecipe` | `EventCallback<Recipe>` | No | Raised when a favorite card is clicked to view detail |

---

## FavoriteCard

**Path**: `Components/Favorites/FavoriteCard.razor`
**Purpose**: Compact favorite entry card with title, description, heart indicator, and remove action.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Recipe` | `Recipe` | Yes | The favorited recipe |
| `OnRemove` | `EventCallback` | Yes | Raised when "Remove" is clicked |
| `OnSelect` | `EventCallback` | No | Raised when the card body is clicked |

---

## Design Rules for All Components

1. **No service injection in leaf components** — leaf components (RecipeCard, FavoriteCard, IngredientInput, RecipeDetail) receive all data via parameters and raise events via callbacks. Parent components or pages hold service references.
2. **SearchState is injected only in Home.razor** — the single routable page acts as the state coordinator. All child components receive data via parameters.
3. **No `@code` business logic** — components may transform parameters for display (e.g., format minutes as "25 min") but must not call service methods directly.
4. **Event names follow Blazor convention** — `OnXxx` prefix, `EventCallback` or `EventCallback<T>` type.
