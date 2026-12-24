using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using PokemonAPI.Clients;
using PokemonAPI.Models;
using PokemonAPI.Options;
using PokemonAPI.Services;
using PokemonAPI.Services.Exceptions;
using PokemonAPI.Tests.Support;

namespace PokemonAPI.Tests.Services;

public class PokemonServiceTests
{
    private readonly Mock<IPokeApiClient> _client = new();

    private PokemonService CreateService() =>
        new(_client.Object, new MemoryCache(new MemoryCacheOptions()), Microsoft.Extensions.Options.Options.Create(new PokeApiOptions()));

    private static PokemonModel Pikachu() =>
        JsonSerializer.Deserialize<PokemonModel>(
            TestData.Read("pokemon-pikachu.json"),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })!;

    [Fact]
    public async Task GetAsync_ReturnsMappedDto()
    {
        _client.Setup(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>())).ReturnsAsync(Pikachu());

        var dto = await CreateService().GetAsync("pikachu");

        Assert.Equal(25, dto.Id);
        Assert.Equal(new[] { "electric" }, dto.Types);
    }

    [Fact]
    public async Task GetAsync_SecondCall_ComesFromCache()
    {
        _client.Setup(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>())).ReturnsAsync(Pikachu());
        var service = CreateService();

        await service.GetAsync("pikachu");
        await service.GetAsync("pikachu");

        _client.Verify(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenClientReturnsNull_ThrowsNotFound()
    {
        _client.Setup(c => c.GetPokemonAsync("missingno", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PokemonModel?)null);

        await Assert.ThrowsAsync<PokemonNotFoundException>(() => CreateService().GetAsync("missingno"));
    }

    [Fact]
    public async Task GetAsync_WhenClientFails_DoesNotCacheTheFailure()
    {
        _client.SetupSequence(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new PokeApiUnavailableException("fora do ar"))
            .ReturnsAsync(Pikachu());
        var service = CreateService();

        await Assert.ThrowsAsync<PokeApiUnavailableException>(() => service.GetAsync("pikachu"));
        var dto = await service.GetAsync("pikachu");

        Assert.Equal(25, dto.Id);
    }

    private static T Read<T>(string fixture) =>
        JsonSerializer.Deserialize<T>(
            TestData.Read(fixture),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })!;

    [Fact]
    public async Task GetAsync_WithSpeciesName_ResolvesDefaultVariety()
    {
        var deoxysNormal = Pikachu();
        deoxysNormal.Id = 386;
        deoxysNormal.Name = "deoxys-normal";
        _client.Setup(c => c.GetPokemonAsync("deoxys", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PokemonModel?)null);
        _client.Setup(c => c.GetSpeciesAsync("deoxys", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Read<PokemonSpeciesModel>("pokemon-species-deoxys.json"));
        _client.Setup(c => c.GetPokemonAsync("deoxys-normal", It.IsAny<CancellationToken>()))
            .ReturnsAsync(deoxysNormal);

        var dto = await CreateService().GetAsync("deoxys");

        Assert.Equal(386, dto.Id);
        Assert.Equal("deoxys-normal", dto.Name);
    }

    [Fact]
    public async Task GetAsync_WhenNeitherPokemonNorSpeciesExist_ThrowsNotFound()
    {
        _client.Setup(c => c.GetPokemonAsync("missingno", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PokemonModel?)null);
        _client.Setup(c => c.GetSpeciesAsync("missingno", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PokemonSpeciesModel?)null);

        await Assert.ThrowsAsync<PokemonNotFoundException>(() => CreateService().GetAsync("missingno"));
    }

    [Fact]
    public async Task GetNamesAsync_ReturnsAllSpeciesOrderedByNumber()
    {
        _client.Setup(c => c.GetAllSpeciesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Read<NamedAPIResourceList>("pokemon-species-list.json"));

        var names = await CreateService().GetNamesAsync();

        Assert.Equal(new[] { 1, 25, 122, 386, 1025 }, names.Select(n => n.Id));
        Assert.Equal("mr-mime", names.Single(n => n.Id == 122).Name);
    }

    [Fact]
    public async Task GetNamesAsync_SecondCall_ComesFromCache()
    {
        _client.Setup(c => c.GetAllSpeciesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Read<NamedAPIResourceList>("pokemon-species-list.json"));
        var service = CreateService();

        await service.GetNamesAsync();
        await service.GetNamesAsync();

        _client.Verify(c => c.GetAllSpeciesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("https://pokeapi.co/api/v2/pokemon-species/25/", 25)]
    [InlineData("https://pokeapi.co/api/v2/pokemon-species/1025", 1025)]
    [InlineData("https://pokeapi.co/api/v2/pokemon-species/", 0)]
    public void ParseIdFromUrl_ReadsTheTrailingNumber(string url, int expected)
    {
        Assert.Equal(expected, PokemonService.ParseIdFromUrl(url));
    }
}
