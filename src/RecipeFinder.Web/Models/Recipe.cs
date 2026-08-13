namespace RecipeFinder.Web.Models;

public sealed record Recipe
{
    public required string Id               { get; init; }
    public required string Title            { get; init; }
    public required string Description     { get; init; }
    public required string[] Ingredients   { get; init; }
    public required string[] Steps         { get; init; }
    public required int CookingTimeMinutes { get; init; }
    public required string Summary         { get; init; }
}
