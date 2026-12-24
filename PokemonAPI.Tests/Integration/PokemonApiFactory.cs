using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using PokemonAPI.Clients;

namespace PokemonAPI.Tests.Integration;

/// <summary>
/// Sobe a API em memória trocando o cliente da PokéAPI por um mock.
/// </summary>
public sealed class PokemonApiFactory : WebApplicationFactory<Program>
{
    public Mock<IPokeApiClient> PokeApi { get; } = new();

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IPokeApiClient>();
            services.AddSingleton(PokeApi.Object);
        });
    }
}
