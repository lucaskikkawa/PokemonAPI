using System.Net;
using PokemonAPI.Clients;
using PokemonAPI.Services.Exceptions;
using PokemonAPI.Tests.Support;

namespace PokemonAPI.Tests.Clients;

public class PokeApiClientTests
{
    private static PokeApiClient CreateClient(HttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://pokeapi.test/api/v2/") });

    [Fact]
    public async Task GetPokemonAsync_WhenOk_DeserializesSnakeCaseResponse()
    {
        var handler = StubHttpMessageHandler.Json(TestData.Read("pokemon-pikachu.json"));

        var pokemon = await CreateClient(handler).GetPokemonAsync("pikachu");

        Assert.Equal(new[] { "https://pokeapi.test/api/v2/pokemon/pikachu/" }, handler.RequestedUris);
        Assert.NotNull(pokemon);
        Assert.Equal(25, pokemon.Id);
        Assert.Equal("pikachu", pokemon.Name);
        Assert.Equal(112, pokemon.BaseExperience);
        Assert.Equal(4, pokemon.Height);
        Assert.Equal(60, pokemon.Weight);
        Assert.True(pokemon.IsDefault);
        Assert.Equal(90, pokemon.Stats.Single(s => s.Stat!.Name == "speed").BaseStat);
        Assert.True(pokemon.Sprites!.Other.ContainsKey("official-artwork"));
        Assert.EndsWith("/latest/25.ogg", pokemon.Cries!.Latest);
    }

    [Fact]
    public async Task GetPokemonAsync_WhenNotFound_ReturnsNull()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NotFound);

        var pokemon = await CreateClient(handler).GetPokemonAsync("missingno");

        Assert.Null(pokemon);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task GetPokemonAsync_WhenUpstreamFails_ThrowsUnavailable(HttpStatusCode status)
    {
        var handler = StubHttpMessageHandler.Status(status);

        await Assert.ThrowsAsync<PokeApiUnavailableException>(
            () => CreateClient(handler).GetPokemonAsync("pikachu"));
    }

    [Fact]
    public async Task GetPokemonAsync_WhenNetworkFails_ThrowsUnavailable()
    {
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("sem rede"));

        await Assert.ThrowsAsync<PokeApiUnavailableException>(
            () => CreateClient(handler).GetPokemonAsync("pikachu"));
    }

    [Fact]
    public async Task GetPokemonAsync_WhenBodyIsInvalid_ThrowsUnavailable()
    {
        var handler = StubHttpMessageHandler.Json("<html>erro</html>");

        await Assert.ThrowsAsync<PokeApiUnavailableException>(
            () => CreateClient(handler).GetPokemonAsync("pikachu"));
    }
}
