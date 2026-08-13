namespace RecipeFinder.Web.Models;

public sealed record RecipeMatchResult
{
    public required Recipe Recipe                          { get; init; }
    public required IReadOnlyList<string> MatchedIngredients  { get; init; }
    public required IReadOnlyList<string> MissingIngredients { get; init; }
    public required int MatchPercentage                    { get; init; }
    public required string Explanation                     { get; init; }
}
