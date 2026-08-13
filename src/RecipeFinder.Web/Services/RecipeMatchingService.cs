using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.Services;

public sealed class RecipeMatchingService : IRecipeMatchingService
{
    private readonly IRecipeCatalogService _catalog;
    private readonly IIngredientNormalizer _normalizer;

    public RecipeMatchingService(IRecipeCatalogService catalog, IIngredientNormalizer normalizer)
    {
        _catalog    = catalog;
        _normalizer = normalizer;
    }

    public IReadOnlyList<RecipeMatchResult> Search(SearchInput input)
    {
        if (input.IsEmpty) return [];

        var inputSet = input.NormalizedIngredients.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var results = new List<(RecipeMatchResult Result, int CatalogIndex)>();
        var allRecipes = _catalog.GetAll();

        for (int i = 0; i < allRecipes.Count; i++)
        {
            var recipe = allRecipes[i];
            var matched = new List<string>();
            var missing = new List<string>();

            foreach (var ingredient in recipe.Ingredients)
            {
                var norm = _normalizer.Normalize(ingredient);
                if (IsIngredientMatch(norm, inputSet))
                    matched.Add(ingredient);
                else
                    missing.Add(ingredient);
            }

            if (matched.Count == 0) continue;

            var pct = (int)Math.Floor(matched.Count * 100.0 / recipe.Ingredients.Length);
            var explanation = $"Matched {matched.Count} of {recipe.Ingredients.Length} ingredients ({pct}%).";

            results.Add((new RecipeMatchResult
            {
                Recipe               = recipe,
                MatchedIngredients   = matched.AsReadOnly(),
                MissingIngredients   = missing.AsReadOnly(),
                MatchPercentage      = pct,
                Explanation          = explanation
            }, i));
        }

        // Stable sort: descending percentage, then catalog order for ties
        return results
            .OrderByDescending(x => x.Result.MatchPercentage)
            .ThenBy(x => x.CatalogIndex)
            .Take(3)
            .Select(x => x.Result)
            .ToList()
            .AsReadOnly();
    }

    private static bool IsIngredientMatch(string normalizedIngredient, HashSet<string> inputSet)
    {
        if (string.IsNullOrWhiteSpace(normalizedIngredient))
        {
            return false;
        }

        if (inputSet.Contains(normalizedIngredient))
        {
            return true;
        }

        var ingredientTokens = normalizedIngredient.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (ingredientTokens.Any(inputSet.Contains))
        {
            return true;
        }

        if (inputSet.Any(input => normalizedIngredient.Contains(input, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        return false;
    }
}
