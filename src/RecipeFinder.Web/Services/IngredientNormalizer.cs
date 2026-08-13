using System.Text.RegularExpressions;

namespace RecipeFinder.Web.Services;

public sealed class IngredientNormalizer : IIngredientNormalizer
{
    // Requires at least one digit or fraction character before the unit so plain
    // ingredient words like "garlic" or "lemon" are never accidentally stripped.
    private static readonly Regex QuantityUnitRegex = new(
        @"^[\d½¼¾][.\d/½¼¾\s]*(?:cups?|tbsp?|tsp?|teaspoons?|tablespoons?|g|kg|ml|l|oz|lb|lbs|cloves?|handful|pinch|dash|bunch|slices?|piece|pieces|cans?|tins?|packets?|sprigs?)\s*(?:of\s+)?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Leading bare numbers (e.g. "2 " or "1 ")
    private static readonly Regex LeadingNumberRegex = new(@"^\d+\s+", RegexOptions.Compiled);

    // Non-alpha characters to strip at the end
    private static readonly Regex NonAlphaRegex = new(@"[^a-z\s]", RegexOptions.Compiled);

    private static readonly HashSet<string> Articles = new(StringComparer.OrdinalIgnoreCase)
        { "of", "the", "a", "an" };

    // Minimal plural → singular map for catalog vocabulary
    private static readonly Dictionary<string, string> PluralMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tomatoes"]  = "tomato",
        ["onions"]    = "onion",
        ["eggs"]      = "egg",
        ["cloves"]    = "clove",
        ["potatoes"]  = "potato",
        ["leaves"]    = "leaf",
        ["peppers"]   = "pepper",
        ["bananas"]   = "banana",
        ["fillets"]   = "fillet",
        ["carrots"]   = "carrot",
        ["mushrooms"] = "mushroom",
        ["noodles"]   = "noodle",
        ["pancakes"]  = "pancake",
    };

    public string Normalize(string rawIngredient)
    {
        if (string.IsNullOrWhiteSpace(rawIngredient)) return string.Empty;

        var s = rawIngredient.Trim().ToLowerInvariant();

        // Strip leading quantity+unit patterns, then bare leading numbers
        s = QuantityUnitRegex.Replace(s, string.Empty).Trim();
        s = LeadingNumberRegex.Replace(s, string.Empty).Trim();

        // Remove articles at word boundaries
        var words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Where(w => !Articles.Contains(w))
                     .ToList();
        s = string.Join(" ", words);

        // Apply plural map per token
        var normalized = s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                          .Select(w => PluralMap.TryGetValue(w, out var singular) ? singular : w)
                          .ToList();
        s = string.Join(" ", normalized);

        // Strip remaining non-alpha characters (hyphens, parentheses, etc.)
        s = NonAlphaRegex.Replace(s, string.Empty).Trim();

        // Collapse multiple spaces
        return string.Join(" ", s.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public IReadOnlyList<string> ParseAndNormalize(string commaSeparatedInput)
    {
        if (string.IsNullOrWhiteSpace(commaSeparatedInput)) return [];

        return commaSeparatedInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(Normalize)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }
}
