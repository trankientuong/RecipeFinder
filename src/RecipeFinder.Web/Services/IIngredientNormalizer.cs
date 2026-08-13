using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.Services;

public interface IIngredientNormalizer
{
    string Normalize(string rawIngredient);
    IReadOnlyList<string> ParseAndNormalize(string commaSeparatedInput);
}
