using PokemonAPI.Services;

namespace PokemonAPI.Tests.Services;

public class PokemonNameNormalizerTests
{
    [Theory]
    [InlineData("Pikachu", "pikachu")]
    [InlineData("  pikachu  ", "pikachu")]
    [InlineData("Mr. Mime", "mr-mime")]
    [InlineData("mr mime", "mr-mime")]
    [InlineData("Farfetch'd", "farfetchd")]
    [InlineData("Nidoran♀", "nidoran-f")]
    [InlineData("Nidoran♂", "nidoran-m")]
    [InlineData("Flabébé", "flabebe")]
    [InlineData("Type: Null", "type-null")]
    [InlineData("Ho-Oh", "ho-oh")]
    [InlineData("025", "25")]
    [InlineData("25", "25")]
    public void Normalize_ConvertsToPokeApiFormat(string input, string expected)
    {
        Assert.Equal(expected, PokemonNameNormalizer.Normalize(input));
    }
}
