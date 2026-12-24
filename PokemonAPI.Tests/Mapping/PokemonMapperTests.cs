using System.Text.Json;
using PokemonAPI.Mapping;
using PokemonAPI.Models;
using PokemonAPI.Tests.Support;

namespace PokemonAPI.Tests.Mapping;

public class PokemonMapperTests
{
    private static readonly JsonSerializerOptions SnakeCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private static PokemonModel LoadPikachu() =>
        JsonSerializer.Deserialize<PokemonModel>(TestData.Read("pokemon-pikachu.json"), SnakeCase)!;

    [Fact]
    public void ToDto_MapsTheFieldsTheFrontUses()
    {
        var dto = PokemonMapper.ToDto(LoadPikachu());

        Assert.Equal(25, dto.Id);
        Assert.Equal("pikachu", dto.Name);
        Assert.Equal(112, dto.BaseExperience);
        Assert.Equal(0.4m, dto.HeightMeters);
        Assert.Equal(6.0m, dto.WeightKilograms);
        Assert.Equal(new[] { "electric" }, dto.Types);
        Assert.Equal(6, dto.Stats.Count);
        Assert.Equal(35, dto.Stats.Single(s => s.Name == "hp").BaseValue);
        Assert.Contains(dto.Abilities, a => a.Name == "lightning-rod" && a.IsHidden);
        Assert.EndsWith("/official-artwork/25.png", dto.ArtworkUrl);
        Assert.EndsWith("/latest/25.ogg", dto.Cries.Latest);
        Assert.EndsWith("/legacy/25.ogg", dto.Cries.Legacy);
    }

    [Fact]
    public void ToDto_OrdersTypesBySlot()
    {
        var model = LoadPikachu();
        model.Types =
        [
            new PokemonType { Slot = 2, Type = new NamedAPIResource { Name = "flying" } },
            new PokemonType { Slot = 1, Type = new NamedAPIResource { Name = "normal" } }
        ];

        var dto = PokemonMapper.ToDto(model);

        Assert.Equal(new[] { "normal", "flying" }, dto.Types);
    }

    [Fact]
    public void ToDto_WithoutOfficialArtwork_FallsBackToDefaultSprite()
    {
        var model = LoadPikachu();
        model.Sprites!.Other.Clear();

        var dto = PokemonMapper.ToDto(model);

        Assert.EndsWith("/sprites/pokemon/25.png", dto.ArtworkUrl);
    }

    [Fact]
    public void ToDto_WithoutLegacyCry_KeepsLatestOnly()
    {
        var model = LoadPikachu();
        model.Cries!.Legacy = null;

        var dto = PokemonMapper.ToDto(model);

        Assert.NotNull(dto.Cries.Latest);
        Assert.Null(dto.Cries.Legacy);
    }
}
