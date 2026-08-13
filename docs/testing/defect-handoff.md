# Defect Handoff Status

## Scope

This handoff records development investigation, fix scope, and validation evidence for the two confirmed defects:
- DEF-FUNC-001
- DEF-FUNC-002

QC retest status is intentionally not marked as passed in this document.

## Defect Status

| Defect ID | Summary | Root Cause | DEV Fix Status | QC Retest Status |
| --- | --- | --- | --- | --- |
| DEF-FUNC-001 | Cover disappears too early while opening | Immediate view swap from `Cover` to `Search` removed the cover before transition completion; no duplicate-click guard | Fixed in development branch | Pending QC retest |
| DEF-FUNC-002 | Search returns no recipes for valid inputs | Matching required strict full-string equality, so single-term inputs (for example `chicken`) did not match multi-word catalog ingredients (for example `chicken breast`) | Fixed in development branch | Pending QC retest |

## Investigation Notes

### DEF-FUNC-001

Confirmed findings:
- `Home.razor` switched from cover to spread immediately after open action.
- Cover and spread were not coordinated under an explicit transition state.
- Open action could be triggered repeatedly during transition.

Implemented changes:
- Added `Opening` view state in `AppView`.
- Added `IsOpeningBook` state and guarded open action against re-entry.
- Kept cover rendered during opening and disabled interaction while opening.
- Added reduced-motion-aware transition delay path.

### DEF-FUNC-002

Confirmed findings:
- Catalog JSON exists and is reachable as static asset at `/data/recipes.json`.
- Catalog deserializes to a non-zero list and is DI-registered correctly.
- Input contract remains comma-separated normalization.
- Strict exact match logic caused false negatives for valid, shorter terms.

Implemented changes:
- Added `ILogger<RecipeCatalogService>` diagnostics for load path, success count, and parse failures.
- Preserved explicit parsing error behavior (parse failures are logged and rethrown with context).
- Updated matching to allow deterministic token-overlap fallback in addition to exact normalized matches.

## Validation Evidence (DEV)

Automated:
- `dotnet build`: success.
- `dotnet test`: success, 46 passed, 0 failed.
- Added targeted tests:
  - `RecipeMatchingServiceTests.Search_SingleTokenInput_MatchesMultiWordIngredient`
  - `RecipeCatalogServiceTests.Constructor_MalformedJson_ThrowsInvalidOperationWithContext` (asserts contextual `InvalidOperationException` wrapping parse failure)

Runtime/manual checks:
- Started app locally and confirmed startup catalog logs.
- Confirmed static endpoint returns catalog data: `GET /data/recipes.json`.
- Manually exercised open-book flow and observed transition behavior.
- Manually searched `chicken, garlic` and confirmed ranked results are returned.

## DEV Handoff To QC

Please execute QC retest for the following:
1. DEF-FUNC-001: verify cover remains visible during opening transition, duplicate clicks do not trigger unstable state, and reduced-motion setting yields near-immediate transition behavior.
2. DEF-FUNC-002: verify representative valid inputs produce non-empty deterministic ranked results, including partial term inputs that map to multi-word ingredient entries.
3. Regression: favorites add/remove and restore-after-refresh behaviors remain unchanged.

QC gate:
- Status remains `Pending QC retest` until QA execution evidence is attached.
