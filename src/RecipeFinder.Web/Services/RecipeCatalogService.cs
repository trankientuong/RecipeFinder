using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.Services;

public sealed class RecipeCatalogService : IRecipeCatalogService
{
    private readonly IReadOnlyList<Recipe> _catalog;
    private readonly ILogger<RecipeCatalogService> _logger;

    public RecipeCatalogService(IWebHostEnvironment env, ILogger<RecipeCatalogService> logger)
    {
        _logger = logger;
        var path = Path.Combine(env.WebRootPath, "data", "recipes.json");
        _logger.LogInformation("Loading recipe catalog from {CatalogPath}", path);

        if (!File.Exists(path))
        {
            _logger.LogError("Recipe catalog file was not found at {CatalogPath}", path);
            throw new InvalidOperationException($"Recipe catalog file was not found: {path}");
        }

        var list = LoadCatalog(path);
        ValidateCatalog(list);

        _catalog = list.AsReadOnly();
        _logger.LogInformation("Recipe catalog loaded successfully with {RecipeCount} recipes.", _catalog.Count);
    }

    public IReadOnlyList<Recipe> GetAll() => _catalog;

    public Recipe? GetById(string id) =>
        _catalog.FirstOrDefault(r => string.Equals(r.Id, id, StringComparison.OrdinalIgnoreCase));

    private List<Recipe> LoadCatalog(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<Recipe>>(stream, options)
                   ?? throw new InvalidOperationException("recipes.json deserialized to null.");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Recipe catalog JSON could not be parsed from {CatalogPath}", path);
            throw new InvalidOperationException($"Recipe catalog JSON could not be parsed: {path}", ex);
        }
    }

    private static void ValidateCatalog(List<Recipe> list)
    {
        if (list.Count is < 6 or > 8)
            throw new InvalidOperationException($"Catalog must contain 6–8 recipes; found {list.Count}.");

        var ids = list.Select(r => r.Id).ToList();
        if (ids.Distinct().Count() != ids.Count)
            throw new InvalidOperationException("Duplicate recipe IDs found in catalog.");

        foreach (var r in list)
            ValidateRecipe(r);
    }

    private static void ValidateRecipe(Recipe recipe)
    {
        if (string.IsNullOrWhiteSpace(recipe.Id)) throw new InvalidOperationException("Recipe Id must not be empty.");
        if (string.IsNullOrWhiteSpace(recipe.Title)) throw new InvalidOperationException("Recipe Title must not be empty.");
        if (recipe.Ingredients is null || recipe.Ingredients.Length == 0) throw new InvalidOperationException($"Recipe '{recipe.Id}' has no ingredients.");
        if (recipe.Steps is null || recipe.Steps.Length == 0) throw new InvalidOperationException($"Recipe '{recipe.Id}' has no steps.");
        if (recipe.CookingTimeMinutes <= 0) throw new InvalidOperationException($"Recipe '{recipe.Id}' has invalid cooking time.");
    }
}
