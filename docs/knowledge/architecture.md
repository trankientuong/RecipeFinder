# Recipe Finder Architecture

## Current baseline

- Application stack: .NET 10, C# 13, Blazor Web App with **global Interactive Server rendering**.
- Harness assets live under `.github/agents`, `.github/instructions`, and `.github/skills`.
- Spec Kit bootstrap assets live under `.specify`.

## Solution structure

```
RecipeFinder.sln
src/RecipeFinder.Web/          # Single Blazor Web App project (.NET 10)
  Components/_Imports.razor    # Global using directives for all sub-namespaces
  Components/App.razor         # Routes + HeadOutlet with @rendermode InteractiveServer
  Components/Routes.razor
  Components/Layout/MainLayout.razor  # Bare shell — no nav sidebar
  Components/Pages/Home.razor  # @page "/" — single state coordinator
  Components/Book/             # BookCover.razor, BookSpread.razor
  Components/Search/           # SearchPanel.razor, IngredientInput.razor
  Components/Results/          # ResultsList.razor, RecipeCard.razor
  Components/Details/          # RecipeDetail.razor
  Components/Favorites/        # FavoritesList.razor, FavoriteCard.razor
  Models/                      # Recipe.cs, RecipeMatchResult.cs, SearchInput.cs
  Services/                    # Interfaces + implementations for catalog, normalizer, matcher, favorites
  State/                       # AppView.cs, SearchState.cs
  wwwroot/css/app.css          # Custom CSS — no Bootstrap, no framework
  wwwroot/data/recipes.json    # 8-recipe curated catalog
  Program.cs                   # DI registrations; Bootstrap reference removed
tests/RecipeFinder.Tests/      # Single xUnit test project
  Services/                    # IngredientNormalizerTests, RecipeMatchingServiceTests,
                               #   RecipeCatalogServiceTests, FavoritesServiceTests
  TestHelpers/MockJSRuntime.cs # In-memory localStorage test double
```

### DI registration table (Program.cs)

| Service | Lifetime | Notes |
|---------|----------|-------|
| `RecipeCatalogService` | Singleton | Loads and validates recipes.json at startup |
| `IngredientNormalizer` | Singleton | Stateless; regex-based; static plural map |
| `RecipeMatchingService` | Singleton | Jaccard overlap; stable-sort; top-3 cap |
| `FavoritesService` | Scoped | Owns `IJSRuntime`; pre-render guard on all localStorage calls |
| `SearchState` | Scoped | Mutable UI state per circuit; event-driven re-render |

### localStorage

- Key: `"recipefinder.favorites"` — JSON array of recipe ID strings
- Initialized in `Home.razor.OnAfterRenderAsync(firstRender: true)` to avoid SSR pre-render exceptions

## Layer boundaries

| Layer | Location | Notes |
|-------|----------|-------|
| Presentation | `Components/` (Razor) | No business logic; data via parameters, actions via EventCallback |
| UI State | `State/SearchState.cs` | Scoped per circuit; single source of truth for AppView and search state |
| Business Logic | `Services/` (C# classes) | Pure C# — no Blazor or HTTP dependencies; directly unit-testable |
| Data | `wwwroot/data/recipes.json` | Static JSON; loaded at startup into a singleton in-memory catalog |
| Persistence | Browser localStorage | Favorite IDs only; accessed via IJSRuntime in scoped FavoritesService |

## Key decisions (approved 2026-08-13)

- **No database, no EF Core** — recipe catalog is a JSON file, loaded once at startup.
- **No external APIs, no AI at runtime** — deterministic ingredient matching only.
- **No authentication** — single-user demo; no user accounts.
- **No third-party UI framework** — custom CSS with CSS custom properties; no Bootstrap, Tailwind, or MudBlazor.
- **No MediatR / CQRS** — direct DI service injection into components.
- **Favorites in localStorage** — IDs stored as a JSON array under key `recipefinder.favorites`; scoped FavoritesService handles pre-render guard.
- **Ingredient matching** — Jaccard-style overlap score (matched / recipe total), integer percentage, stable sort for ties.

## Design artifacts

- Plan: [specs/001-recipe-search/plan.md](../../specs/001-recipe-search/plan.md)
- Research: [specs/001-recipe-search/research.md](../../specs/001-recipe-search/research.md)
- Data model: [specs/001-recipe-search/data-model.md](../../specs/001-recipe-search/data-model.md)
- Contracts: [specs/001-recipe-search/contracts/](../../specs/001-recipe-search/contracts/)
- Quickstart: [specs/001-recipe-search/quickstart.md](../../specs/001-recipe-search/quickstart.md)

## Expected use

- Keep this file focused on confirmed architecture, integration boundaries, and delivery structure.
- Add diagrams or section links only when they are backed by implemented or approved design artifacts.