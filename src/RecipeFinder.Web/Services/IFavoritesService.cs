namespace RecipeFinder.Web.Services;

public interface IFavoritesService
{
    Task<IReadOnlyList<string>> GetFavoriteIdsAsync();
    Task<bool> IsFavoriteAsync(string recipeId);
    Task AddFavoriteAsync(string recipeId);
    Task RemoveFavoriteAsync(string recipeId);
    Task<bool> ToggleFavoriteAsync(string recipeId);
}
