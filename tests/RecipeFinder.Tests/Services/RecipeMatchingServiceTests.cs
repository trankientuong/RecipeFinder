using RecipeFinder.Web.Models;
using RecipeFinder.Web.Services;
using NSubstitute;

namespace RecipeFinder.Tests.Services;

public sealed class RecipeMatchingServiceTests
{
    private static Recipe MakeRecipe(string id, params string[] ingredients) => new()
    {
        Id                 = id,
        Title              = id,
        Description        = string.Empty,
        Ingredients        = ingredients,
        Steps              = ["step"],
        CookingTimeMinutes = 10,
        Summary            = string.Empty
    };

    private static SearchInput Input(IIngredientNormalizer normalizer, string raw)
    {
        var tokens = normalizer.ParseAndNormalize(raw);
        return new SearchInput { RawInput = raw, NormalizedIngredients = tokens };
    }

    // ── Fixture catalog helpers ──────────────────────────────
    private static (RecipeMatchingService svc, IIngredientNormalizer norm) BuildSvc(params Recipe[] recipes)
    {
        var catalog = Substitute.For<IRecipeCatalogService>();
        catalog.GetAll().Returns(recipes);
        var norm = new IngredientNormalizer();
        return (new RecipeMatchingService(catalog, norm), norm);
    }

    // ── Empty input ──────────────────────────────────────────
    [Fact]
    public void Search_EmptyInput_ReturnsEmpty()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "egg"));
        var result = svc.Search(Input(norm, ""));
        Assert.Empty(result);
    }

    // ── Zero-match exclusion ─────────────────────────────────
    [Fact]
    public void Search_NoOverlap_ReturnsEmpty()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "spaghetti", "pancetta"));
        var result = svc.Search(Input(norm, "dragonfruit, unicorn horn"));
        Assert.Empty(result);
    }

    // ── Partial match ────────────────────────────────────────
    [Fact]
    public void Search_PartialMatch_IncludesResult()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "egg", "butter", "flour"));
        var result = svc.Search(Input(norm, "egg"));
        Assert.Single(result);
        Assert.Contains("egg", result[0].MatchedIngredients);
        Assert.Equal(2, result[0].MissingIngredients.Count);
    }

    // ── Full match ───────────────────────────────────────────
    [Fact]
    public void Search_FullMatch_Returns100Percent()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "egg", "butter"));
        var result = svc.Search(Input(norm, "egg, butter"));
        Assert.Single(result);
        Assert.Equal(100, result[0].MatchPercentage);
        Assert.Empty(result[0].MissingIngredients);
    }

    // ── Top-3 cap ────────────────────────────────────────────
    [Fact]
    public void Search_FourMatchingRecipes_ReturnsOnlyThree()
    {
        var recipes = Enumerable.Range(1, 4)
            .Select(i => MakeRecipe($"r{i}", "egg"))
            .ToArray();
        var (svc, norm) = BuildSvc(recipes);
        var result = svc.Search(Input(norm, "egg"));
        Assert.Equal(3, result.Count);
    }

    // ── Stable sort / tie-breaking ───────────────────────────
    [Fact]
    public void Search_TiedScores_OrderFollowsCatalog()
    {
        var r1 = MakeRecipe("r1", "egg");
        var r2 = MakeRecipe("r2", "egg");
        var (svc, norm) = BuildSvc(r1, r2);
        var result = svc.Search(Input(norm, "egg"));
        Assert.Equal("r1", result[0].Recipe.Id);
        Assert.Equal("r2", result[1].Recipe.Id);
    }

    // ── Explanation template ─────────────────────────────────
    [Fact]
    public void Search_Explanation_MatchesDeterministicTemplate()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "egg", "butter"));
        var result = svc.Search(Input(norm, "egg"));
        Assert.Equal("Matched 1 of 2 ingredients (50%).", result[0].Explanation);
    }

    // ── Ranking order ────────────────────────────────────────
    [Fact]
    public void Search_MultipleRecipes_HigherPercentageFirst()
    {
        var r1 = MakeRecipe("r1", "egg", "butter", "flour");  // 33% with "egg"
        var r2 = MakeRecipe("r2", "egg", "butter");            // 50% with "egg"
        var (svc, norm) = BuildSvc(r1, r2);
        var result = svc.Search(Input(norm, "egg"));
        Assert.Equal("r2", result[0].Recipe.Id);
        Assert.Equal("r1", result[1].Recipe.Id);
    }

    // ── Duplicate input tokens ───────────────────────────────
    [Fact]
    public void Search_DuplicateInputIngredients_MatchedOnce()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "egg", "butter"));
        var result = svc.Search(Input(norm, "egg, egg, EGG"));
        Assert.Single(result);
        Assert.Single(result[0].MatchedIngredients);
    }

    [Fact]
    public void Search_SingleTokenInput_MatchesMultiWordIngredient()
    {
        var (svc, norm) = BuildSvc(MakeRecipe("r1", "chicken breast", "garam masala"));
        var result = svc.Search(Input(norm, "chicken"));

        Assert.Single(result);
        Assert.Equal("r1", result[0].Recipe.Id);
        Assert.Contains("chicken breast", result[0].MatchedIngredients);
    }
}
