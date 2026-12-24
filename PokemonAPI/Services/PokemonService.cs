using System.Net;
using System.Text.Json;
using PokemonAPI.Models;
using PokemonAPI.Services.Exceptions;
using PokemonAPI.Services.Interface;

namespace PokemonAPI.Services
{
    public class PokemonService : IPokemonService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PokemonModel> GetByName(string nome)
        {
            string url = $"https://pokeapi.co/api/v2/pokemon/{nome}/";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new PokemonNotFoundException("Este pokemon não existe em nosso banco de dados");
            }

            response.EnsureSuccessStatusCode();

            await using Stream body = await response.Content.ReadAsStreamAsync();

            PokemonModel? pokemon = await JsonSerializer.DeserializeAsync<PokemonModel>(body, JsonOptions);

            return pokemon ?? throw new InvalidOperationException("A PokéAPI retornou uma resposta vazia.");
        }
    }
}
