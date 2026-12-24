using System.Net;
using System.Text.Json;
using Polly;
using PokemonAPI.Models;
using PokemonAPI.Services.Exceptions;

namespace PokemonAPI.Clients
{
    /// <summary>
    /// Cliente HTTP tipado da PokéAPI. A URL base e a política de resiliência são configuradas no Program.cs.
    /// </summary>
    public class PokeApiClient : IPokeApiClient
    {
        internal static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly HttpClient _httpClient;

        public PokeApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<PokemonModel?> GetPokemonAsync(string nameOrId, CancellationToken cancellationToken = default)
        {
            return GetAsync<PokemonModel>($"pokemon/{Uri.EscapeDataString(nameOrId)}/", cancellationToken);
        }

        public Task<PokemonSpeciesModel?> GetSpeciesAsync(string nameOrId, CancellationToken cancellationToken = default)
        {
            return GetAsync<PokemonSpeciesModel>($"pokemon-species/{Uri.EscapeDataString(nameOrId)}/", cancellationToken);
        }

        public async Task<NamedAPIResourceList> GetAllSpeciesAsync(CancellationToken cancellationToken = default)
        {
            // O limite alto traz todas as espécies numa página só (são cerca de mil).
            return await GetAsync<NamedAPIResourceList>("pokemon-species/?limit=100000", cancellationToken)
                ?? throw new PokeApiUnavailableException("A PokéAPI não encontrou a lista de espécies.");
        }

        private async Task<T?> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken) where T : class
        {
            HttpResponseMessage response;

            try
            {
                response = await _httpClient.GetAsync(relativeUrl, cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                throw new PokeApiUnavailableException("Não foi possível falar com a PokéAPI.", ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new PokeApiUnavailableException("A PokéAPI demorou demais para responder.", ex);
            }
            catch (ExecutionRejectedException ex)
            {
                // Timeout ou circuit breaker da política de resiliência.
                throw new PokeApiUnavailableException("A PokéAPI está indisponível no momento.", ex);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new PokeApiUnavailableException(
                        $"A PokéAPI respondeu com o status {(int)response.StatusCode}.");
                }

                await using Stream body = await response.Content.ReadAsStreamAsync(cancellationToken);

                try
                {
                    return await JsonSerializer.DeserializeAsync<T>(body, JsonOptions, cancellationToken)
                        ?? throw new PokeApiUnavailableException("A PokéAPI retornou uma resposta vazia.");
                }
                catch (JsonException ex)
                {
                    throw new PokeApiUnavailableException("A PokéAPI retornou uma resposta inválida.", ex);
                }
            }
        }
    }
}
