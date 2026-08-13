# Contract: recipes.json Schema

**Feature**: 001-recipe-search
**Date**: 2026-08-13
**File location**: `src/RecipeFinder.Web/wwwroot/data/recipes.json`
**Related**: [data-model.md](../data-model.md)

---

## JSON Schema (informal)

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "type": "array",
  "minItems": 6,
  "maxItems": 8,
  "items": {
    "type": "object",
    "required": ["id", "title", "description", "ingredients", "steps", "cookingTimeMinutes", "summary"],
    "additionalProperties": false,
    "properties": {
      "id": {
        "type": "string",
        "pattern": "^[a-z0-9-]+$",
        "description": "Unique URL-safe slug. Lowercase alphanumeric and hyphens only."
      },
      "title": {
        "type": "string",
        "minLength": 1
      },
      "description": {
        "type": "string",
        "minLength": 1,
        "description": "One or two sentences introducing the dish."
      },
      "ingredients": {
        "type": "array",
        "minItems": 1,
        "maxItems": 15,
        "items": { "type": "string", "minLength": 1 },
        "description": "As written in a recipe book, e.g. '2 eggs', '200g spaghetti'."
      },
      "steps": {
        "type": "array",
        "minItems": 1,
        "items": { "type": "string", "minLength": 1 },
        "description": "Ordered preparation steps as full sentences."
      },
      "cookingTimeMinutes": {
        "type": "integer",
        "minimum": 1,
        "description": "Total cooking time in minutes."
      },
      "summary": {
        "type": "string",
        "minLength": 1,
        "description": "One-line deterministic summary shown on result cards."
      }
    }
  }
}
```

---

## Catalog Content (6–8 recipes)

The curated catalog must cover a variety of cuisines and ingredient profiles to make search results meaningful. The following eight recipes are specified for the initial catalog:

| # | ID | Title | Key Ingredients |
|---|-----|-------|-----------------|
| 1 | `spaghetti-carbonara` | Spaghetti Carbonara | eggs, pancetta, pecorino, spaghetti, black pepper |
| 2 | `chicken-tikka-masala` | Chicken Tikka Masala | chicken, yogurt, tomatoes, onion, garlic, ginger, cream, spices |
| 3 | `avocado-toast` | Avocado Toast | bread, avocado, lemon, salt, chilli flakes, olive oil |
| 4 | `mushroom-risotto` | Mushroom Risotto | arborio rice, mushrooms, onion, garlic, white wine, parmesan, butter, broth |
| 5 | `beef-tacos` | Beef Tacos | beef mince, taco shells, lettuce, tomato, cheddar, sour cream, cumin, paprika |
| 6 | `vegetable-stir-fry` | Vegetable Stir-Fry | broccoli, carrots, bell pepper, soy sauce, garlic, ginger, sesame oil, noodles |
| 7 | `lemon-garlic-salmon` | Lemon Garlic Salmon | salmon fillet, lemon, garlic, butter, dill, olive oil, salt, black pepper |
| 8 | `banana-pancakes` | Banana Pancakes | banana, eggs, flour, milk, baking powder, butter, maple syrup |

These eight recipes are intentionally chosen so that common household ingredients (eggs, garlic, butter, lemon) appear across multiple recipes, making the matching and scoring logic exercise its ranking path in typical demo searches.

---

## Deserialization Contract (C# → JSON property mapping)

`System.Text.Json` default behavior is used. Property names in JSON use **camelCase** to match the default serializer convention. The `Recipe` record uses `JsonPropertyName` attributes if needed to override, or `JsonNamingPolicy.CamelCase` is set globally in `Program.cs`.

```csharp
// Program.cs — global JSON options
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.PropertyNameCaseInsensitive = true);

// Or equivalently for IWebHostEnvironment-based load:
var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
```

---

## Startup Validation

`RecipeCatalogService` performs the following checks immediately after deserialization:

1. Catalog count is in the range [6, 8] — throws `InvalidOperationException` if not.
2. All `Id` values are unique — throws `InvalidOperationException` if duplicates found.
3. No required field is null or empty — throws `InvalidOperationException` on first violation.

This ensures configuration errors surface at startup rather than at runtime.
