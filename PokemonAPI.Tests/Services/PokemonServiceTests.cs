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
}
