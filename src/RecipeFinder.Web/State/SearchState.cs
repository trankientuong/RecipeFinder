using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.State;

public sealed class SearchState
{
    public AppView CurrentView { get; set; } = AppView.Cover;
    public bool IsOpeningBook  { get; set; }
    public string RawInput     { get; set; } = string.Empty;
    public bool IsSearching    { get; set; }
    public IReadOnlyList<RecipeMatchResult> Results { get; set; } = [];
    public Recipe? SelectedRecipe { get; set; }
    public IReadOnlyList<string> FavoriteIds { get; set; } = [];

    public event Action? StateChanged;
    public void NotifyStateChanged() => StateChanged?.Invoke();
}
