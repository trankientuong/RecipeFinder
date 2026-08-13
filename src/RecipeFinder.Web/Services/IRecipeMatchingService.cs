using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.Services;

public interface IRecipeMatchingService
{
    /// <summary>Returns up to 3 results ranked by match percentage descending.
    /// Recipes scoring 0% are excluded. Ties follow catalog order.</summary>
    IReadOnlyList<RecipeMatchResult> Search(SearchInput input);
}
