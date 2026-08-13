# Implementation Plan: Recipe Search

**Branch**: `001-recipe-search` | **Date**: 2026-08-13 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-recipe-search/spec.md`

## Summary

Build a .NET 10 Blazor Web App (global Interactive Server rendering) that lets a user enter comma-separated ingredients, match them deterministically against a local JSON catalog of six to eight recipes, display up to three ranked results with match data, show full recipe detail, and persist favorite recipe IDs in browser localStorage — all styled with custom CSS that reproduces the vintage cookbook UI defined in `docs/knowledge/ui-ux.md`.

## Technical Context

**Language/Version**: C# 13 / .NET 10

**Primary Dependencies**:
- `Microsoft.AspNetCore.Components.Web` (Blazor Web App, Interactive Server, global render mode)
- `System.Text.Json` (JSON deserialization — inbox, no extra package needed)
- `Microsoft.JSInterop` (localStorage access via IJSRuntime — inbox)
- `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `coverlet.collector` (test project)
- `Microsoft.AspNetCore.Components.TestingLibrary` or plain mocking with `Moq`/`NSubstitute` for IJSRuntime (test project)

**Storage**: wwwroot/data/recipes.json (static file, loaded at startup into memory); browser localStorage for favorite IDs only

**Testing**: xUnit with Moq (or NSubstitute) for IJSRuntime mock; no in-browser test runner needed

**Target Platform**: ASP.NET Core 10 on Linux/Windows; rendered in any modern browser

**Project Type**: Blazor Web App (server-side interactive rendering, single web project + one test project)

**Performance Goals**: Search completes in < 100 ms (all in-process, no I/O after startup); page load < 2 s on localhost

**Constraints**:
- No runtime AI, no EF Core, no external APIs, no authentication
- No MediatR, no CQRS, no microservices
- No third-party UI framework (Bootstrap, Tailwind, MudBlazor, etc.)
- Favorites stored only in browser localStorage — no server-side state
- Recipe catalog is fixed at startup (immutable after load)

**Scale/Scope**: 6–8 curated mock recipes; single user; localhost/demo deployment

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-checked after Phase 1 design.*

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Approved specs are the source of truth | ✅ PASS | Plan derived from approved spec.md; no invented requirements |
| II. Smallest complete vertical slice first | ✅ PASS | P1 slice = ingredient search → ranked results → detail → favorite, all in one Blazor project |
| III. AI recommendations limited to curated catalog | ✅ PASS | No AI; deterministic matching against local JSON catalog only |
| IV. App remains usable when AI is unavailable | ✅ PASS | No AI dependency in architecture; the app is fully self-contained |
| V. UI requirements are a delivery contract | ✅ PASS | Custom CSS will implement all visual requirements from docs/knowledge/ui-ux.md |
| Simple architecture for small .NET app | ✅ PASS | One Blazor web project + one xUnit project; no unnecessary layers |
| Requirements traceable to implementation | ✅ PASS | FR-001–FR-012 mapped in data-model and contracts |
| Build and tests pass before DEV→QC handoff | ✅ PASS | quickstart.md documents the mandatory build + test gate |

**Gate result**: PASS — no violations.

## Project Structure

### Documentation (this feature)

```text
specs/001-recipe-search/
├── plan.md              # This file (/speckit-plan output)
├── research.md          # Phase 0 output (/speckit-plan)
├── data-model.md        # Phase 1 output (/speckit-plan)
├── quickstart.md        # Phase 1 output (/speckit-plan)
├── contracts/           # Phase 1 output (/speckit-plan)
│   ├── service-interfaces.md
│   ├── recipes-json-schema.md
│   └── component-parameters.md
└── tasks.md             # Phase 2 output (/speckit-tasks — NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
RecipeFinder.sln

src/
└── RecipeFinder.Web/                    # Blazor Web App (.NET 10, Interactive Server global)
    ├── RecipeFinder.Web.csproj
    ├── Program.cs                        # DI registration, app builder
    ├── App.razor                         # Root component; sets global Interactive Server render mode
    ├── Routes.razor                      # Router component
    │
    ├── Models/                           # Plain C# records — no EF annotations
    │   ├── Recipe.cs
    │   ├── RecipeMatchResult.cs
    │   └── SearchInput.cs
    │
    ├── Services/                         # Business logic — no Blazor/UI dependencies
    │   ├── IRecipeCatalogService.cs
    │   ├── RecipeCatalogService.cs       # Loads & caches JSON catalog at startup
    │   ├── IIngredientNormalizer.cs
    │   ├── IngredientNormalizer.cs       # Deterministic text normalization
    │   ├── IRecipeMatchingService.cs
    │   ├── RecipeMatchingService.cs      # Scoring, ranking, explanation generation
    │   ├── IFavoritesService.cs
    │   └── FavoritesService.cs          # localStorage read/write via IJSRuntime
    │
    ├── State/                            # UI state container (scoped singleton per circuit)
    │   └── SearchState.cs
    │
    ├── Components/                       # Blazor presentation components only
    │   ├── Layout/
    │   │   ├── MainLayout.razor
    │   │   └── NavMenu.razor (optional)
    │   ├── Pages/
    │   │   └── Home.razor               # Single routable page (@page "/")
    │   ├── Book/
    │   │   ├── BookCover.razor          # Closed cover + "Tap to Open" CTA
    │   │   └── BookSpread.razor         # Two-page open spread shell
    │   ├── Search/
    │   │   ├── SearchPanel.razor        # Left page: heading, input, button
    │   │   └── IngredientInput.razor    # Controlled text input + validation feedback
    │   ├── Results/
    │   │   ├── ResultsList.razor        # Right page: result cards or empty state
    │   │   └── RecipeCard.razor         # Single torn-paper card with heart toggle
    │   ├── Details/
    │   │   └── RecipeDetail.razor       # Full recipe view with back action
    │   └── Favorites/
    │       ├── FavoritesList.razor      # Favorites page within book
    │       └── FavoriteCard.razor       # Compact favorite entry
    │
    └── wwwroot/
        ├── data/
        │   └── recipes.json             # 6–8 curated mock recipes
        └── css/
            └── app.css                  # Custom CSS; no framework

tests/
└── RecipeFinder.Tests/                  # xUnit test project
    ├── RecipeFinder.Tests.csproj
    ├── Services/
    │   ├── IngredientNormalizerTests.cs
    │   ├── RecipeMatchingServiceTests.cs
    │   ├── RecipeCatalogServiceTests.cs
    │   └── FavoritesServiceTests.cs
    └── TestHelpers/
        └── MockJSRuntime.cs             # IJSRuntime test double for localStorage
```

**Structure Decision**: Single Blazor Web App project + one xUnit test project. No separate frontend/backend split: the Blazor server model provides server-side rendering with interactive circuits. Services are plain C# classes registered with DI; they have no Blazor or HTTP dependencies and are directly unit-testable.

## Complexity Tracking

*No constitution violations to justify — gate passed cleanly.*
