namespace RecipeFinder.Web.Models;

public sealed record SearchInput
{
    public required string RawInput { get; init; }
    public required IReadOnlyList<string> NormalizedIngredients { get; init; }

    public bool IsEmpty => NormalizedIngredients.Count == 0;
}
