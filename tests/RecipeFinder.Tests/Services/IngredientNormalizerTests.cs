using RecipeFinder.Web.Services;

namespace RecipeFinder.Tests.Services;

public sealed class IngredientNormalizerTests
{
    private readonly IngredientNormalizer _sut = new();

    // ── Empty / whitespace ──────────────────────────────────
    [Fact]
    public void Normalize_EmptyString_ReturnsEmpty()
        => Assert.Equal(string.Empty, _sut.Normalize(string.Empty));

    [Fact]
    public void Normalize_WhitespaceOnly_ReturnsEmpty()
        => Assert.Equal(string.Empty, _sut.Normalize("   "));

    [Fact]
    public void ParseAndNormalize_EmptyString_ReturnsEmptyCollection()
        => Assert.Empty(_sut.ParseAndNormalize(string.Empty));

    [Fact]
    public void ParseAndNormalize_WhitespaceOnly_ReturnsEmptyCollection()
        => Assert.Empty(_sut.ParseAndNormalize("   ,  , "));

    // ── Lowercase & trim ────────────────────────────────────
    [Fact]
    public void Normalize_UppercaseInput_ReturnsLowercase()
        => Assert.Equal("garlic", _sut.Normalize("GARLIC"));

    [Fact]
    public void Normalize_MixedCase_ReturnsLowercase()
        => Assert.Equal("butter", _sut.Normalize("  Butter  "));

    // ── Quantity / unit stripping ────────────────────────────
    [Fact]
    public void Normalize_QuantityPrefix_StripsQuantityAndUnit()
    {
        var result = _sut.Normalize("2 cups flour");
        Assert.Equal("flour", result);
    }

    [Fact]
    public void Normalize_WeightPrefix_StripsWeight()
    {
        var result = _sut.Normalize("200g spaghetti");
        Assert.Equal("spaghetti", result);
    }

    [Fact]
    public void Normalize_FractionalQuantity_StripsQuantity()
    {
        var result = _sut.Normalize("½ tsp salt");
        Assert.Equal("salt", result);
    }

    [Fact]
    public void Normalize_NumericPrefix_StripsNumber()
    {
        var result = _sut.Normalize("3 eggs");
        Assert.Equal("egg", result);
    }

    // ── Plural map ───────────────────────────────────────────
    [Theory]
    [InlineData("tomatoes", "tomato")]
    [InlineData("onions",   "onion")]
    [InlineData("eggs",     "egg")]
    [InlineData("cloves",   "clove")]
    [InlineData("potatoes", "potato")]
    [InlineData("peppers",  "pepper")]
    public void Normalize_PluralForm_ReturnsSingular(string input, string expected)
        => Assert.Equal(expected, _sut.Normalize(input));

    // ── Special characters ───────────────────────────────────
    [Fact]
    public void Normalize_SpecialCharacters_Stripped()
    {
        var result = _sut.Normalize("sun-dried tomato");
        Assert.DoesNotContain("-", result);
    }

    // ── ParseAndNormalize: comma separation & deduplication ──
    [Fact]
    public void ParseAndNormalize_CommaSeparated_ReturnsDistinctTokens()
    {
        var result = _sut.ParseAndNormalize(" eggs , GARLIC, Eggs, butter ");
        Assert.Equal(3, result.Count);
        Assert.Contains("egg",    result);
        Assert.Contains("garlic", result);
        Assert.Contains("butter", result);
    }

    [Fact]
    public void ParseAndNormalize_EmptyTokensInMiddle_Discarded()
    {
        var result = _sut.ParseAndNormalize("eggs,,butter");
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ParseAndNormalize_DeduplicatesAfterNormalization()
    {
        var result = _sut.ParseAndNormalize("tomatoes, tomato");
        Assert.Single(result);
    }
}
