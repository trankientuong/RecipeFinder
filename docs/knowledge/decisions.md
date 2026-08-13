# Recipe Finder Decisions

## Recorded decisions

| Date | Decision | Status | Notes |
| --- | --- | --- | --- |
| 2026-08-13 | Retarget the harness from the source template to Recipe Finder-specific paths and guidance. | Accepted | Preserves the existing BA, Developer, and Test agents. |
| 2026-08-13 | Keep project-specific instruction entry points limited to Blazor, testing, and documentation. | Accepted | Avoids duplicate or irrelevant instruction layers. |
| 2026-08-13 | Use `dotnet new blazor --interactivity Server --all-interactive` for global Interactive Server rendering. | Accepted | Avoids per-component `@rendermode` annotations; enables `IJSRuntime` on all circuits. |
| 2026-08-13 | Load `recipes.json` from `wwwroot/data/` via `IWebHostEnvironment` + `System.Text.Json`; cache in singleton `RecipeCatalogService`. | Accepted | No EF Core, no Embedded Resource; startup validation guards enforce catalog count and ID uniqueness. |
| 2026-08-13 | Ingredient normalization uses a deterministic static plural-map (no stemming library). | Accepted | Covers all ingredient vocabulary in the 8-recipe catalog; trivially testable and dependency-free. Regex requires a leading digit before unit words to avoid stripping word-initial letters. |
| 2026-08-13 | Matching algorithm: Jaccard overlap on recipe ingredient count denominator; integer floor percentage; stable stable sort by percentage descending, then by catalog index ascending. | Accepted | Deterministic for identical inputs; does not favor large input lists. |
| 2026-08-13 | Favorites stored in browser localStorage under key `"recipefinder.favorites"` as a JSON array of ID strings. | Accepted | No server-side session; `FavoritesService` is scoped per circuit. All localStorage calls wrapped in `try/catch InvalidOperationException` as the SSR pre-render guard. |
| 2026-08-13 | `FavoritesService` injects raw `IJSRuntime`; no `Blazored.LocalStorage` package. | Accepted | Minimal dependency surface for a demo-scope project. |
| 2026-08-13 | Single `app.css` with CSS custom properties; Bootstrap reference removed from scaffolded App.razor. | Accepted | No third-party UI framework; custom parchment/leather/wood visual language cannot coexist with Bootstrap resets. |
| 2026-08-13 | xUnit + NSubstitute for service-layer tests; `MockJSRuntime` manually implements `IJSRuntime` to intercept both `InvokeAsync<TValue>` signatures (setItem and removeItem arrive via extension-method dispatch). | Accepted | NSubstitute alone insufficient for localStorage mock because `InvokeVoidAsync` is an extension method, not part of the interface. |
| 2026-08-13 | Cover-open behavior uses an explicit transient `Opening` view with duplicate-click guard and reduced-motion-aware transition duration. | Accepted | Prevents immediate cover disappearance and avoids repeated open requests while the transition is active. |
| 2026-08-13 | Ingredient matching accepts exact normalized ingredient matches and deterministic token-overlap fallback for multi-word ingredients. | Accepted | Fixes false negatives such as `chicken` vs `chicken breast` without introducing fuzzy or AI-based ranking. |

## Pending decisions

- Visual regression tooling (Playwright vs manual) for automated acceptance of CSS changes.