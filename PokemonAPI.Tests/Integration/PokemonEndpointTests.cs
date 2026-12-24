using System.Net;
using System.Text.Json;
using Moq;
using PokemonAPI.Models;
using PokemonAPI.Services.Exceptions;
using PokemonAPI.Tests.Support;

namespace PokemonAPI.Tests.Integration;

public class PokemonEndpointTests : IDisposable
{
    private readonly PokemonApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    private static PokemonModel Pikachu() =>
        JsonSerializer.Deserialize<PokemonModel>(
            TestData.Read("pokemon-pikachu.json"),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })!;

    private static async Task<JsonElement> ReadJson(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    [Fact]
    public async Task Get_ExistingPokemon_Returns200WithDto()
    {
        _factory.PokeApi
            .Setup(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Pikachu());

        var response = await _factory.CreateClient().GetAsync("/api/pokemon/Pikachu");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJson(response);
        Assert.Equal(25, json.GetProperty("id").GetInt32());
        Assert.Equal("pikachu", json.GetProperty("name").GetString());
        Assert.Equal(0.4m, json.GetProperty("heightMeters").GetDecimal());
        Assert.Equal("electric", json.GetProperty("types")[0].GetString());
        Assert.True(json.GetProperty("cries").TryGetProperty("latest", out _));
    }

    [Fact]
    public async Task Get_UnknownPokemon_Returns404ProblemDetails()
    {
        _factory.PokeApi
            .Setup(c => c.GetPokemonAsync("missingno", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PokemonModel?)null);

        var response = await _factory.CreateClient().GetAsync("/api/pokemon/missingno");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(404, (await ReadJson(response)).GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Get_WhenPokeApiFails_Returns502ProblemDetails()
    {
        _factory.PokeApi
            .Setup(c => c.GetPokemonAsync("pikachu", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new PokeApiUnavailableException("fora do ar"));

        var response = await _factory.CreateClient().GetAsync("/api/pokemon/pikachu");

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_InvalidName_Returns400WithoutCallingPokeApi()
    {
        var response = await _factory.CreateClient().GetAsync("/api/pokemon/pika%20chu!");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        _factory.PokeApi.Verify(
            c => c.GetPokemonAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/openapi/v1.json")]
    public async Task InfrastructureEndpoints_Return200(string path)
    {
        var response = await _factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_NameWithSpacesAndDots_IsNormalizedBeforeCallingPokeApi()
    {
        var mrMime = Pikachu();
        mrMime.Name = "mr-mime";
        _factory.PokeApi
            .Setup(c => c.GetPokemonAsync("mr-mime", It.IsAny<CancellationToken>()))
            .ReturnsAsync(mrMime);

        var response = await _factory.CreateClient().GetAsync("/api/pokemon/Mr.%20Mime");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("mr-mime", (await ReadJson(response)).GetProperty("name").GetString());
    }

    [Fact]
    public async Task GetNames_ReturnsListOfIdAndName()
    {
        _factory.PokeApi
            .Setup(c => c.GetAllSpeciesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NamedAPIResourceList
            {
                Count = 1,
                Results = [new NamedAPIResource { Name = "pikachu", Url = "https://pokeapi.co/api/v2/pokemon-species/25/" }]
            });

        var response = await _factory.CreateClient().GetAsync("/api/pokemon/names");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var first = (await ReadJson(response))[0];
        Assert.Equal(25, first.GetProperty("id").GetInt32());
        Assert.Equal("pikachu", first.GetProperty("name").GetString());
    }
}
