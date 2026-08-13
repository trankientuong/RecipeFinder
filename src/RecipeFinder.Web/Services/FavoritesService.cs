using System.Text.Json;
using Microsoft.JSInterop;

namespace RecipeFinder.Web.Services;

public sealed class FavoritesService : IFavoritesService
{
    private const string Key = "recipefinder.favorites";
    private readonly IJSRuntime _js;

    public FavoritesService(IJSRuntime js) => _js = js;

    public async Task<IReadOnlyList<string>> GetFavoriteIdsAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (string.IsNullOrEmpty(json)) return [];
            return JsonSerializer.Deserialize<List<string>>(json)?.AsReadOnly() ?? (IReadOnlyList<string>)[];
        }
        catch (InvalidOperationException) { return []; }  // SSR pre-render guard
        catch (JSException)               { return []; }
    }

    public async Task<bool> IsFavoriteAsync(string recipeId)
    {
        var ids = await GetFavoriteIdsAsync();
        return ids.Contains(recipeId, StringComparer.OrdinalIgnoreCase);
    }

    public async Task AddFavoriteAsync(string recipeId)
    {
        var ids = (await GetFavoriteIdsAsync()).ToList();
        if (ids.Contains(recipeId, StringComparer.OrdinalIgnoreCase)) return;
        ids.Add(recipeId);
        await SaveAsync(ids);
    }

    public async Task RemoveFavoriteAsync(string recipeId)
    {
        var ids = (await GetFavoriteIdsAsync()).ToList();
        ids.RemoveAll(id => string.Equals(id, recipeId, StringComparison.OrdinalIgnoreCase));
        await SaveAsync(ids);
    }

    public async Task<bool> ToggleFavoriteAsync(string recipeId)
    {
        if (await IsFavoriteAsync(recipeId))
        {
            await RemoveFavoriteAsync(recipeId);
            return false;
        }
        await AddFavoriteAsync(recipeId);
        return true;
    }

    private async Task SaveAsync(IEnumerable<string> ids)
    {
        try
        {
            var json = JsonSerializer.Serialize(ids);
            await _js.InvokeVoidAsync("localStorage.setItem", Key, json);
        }
        catch (InvalidOperationException) { }
        catch (JSException)               { }
    }
}
