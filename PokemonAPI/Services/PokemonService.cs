using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PokemonAPI.Clients;
using PokemonAPI.Dtos;
using PokemonAPI.Mapping;
using PokemonAPI.Models;
using PokemonAPI.Options;
using PokemonAPI.Services.Exceptions;
using PokemonAPI.Services.Interface;

namespace PokemonAPI.Services
{
    public class PokemonService : IPokemonService
    {
        private readonly IPokeApiClient _client;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _cacheDuration;

        public PokemonService(IPokeApiClient client, IMemoryCache cache, IOptions<PokeApiOptions> options)
        {
            _client = client;
            _cache = cache;
            _cacheDuration = TimeSpan.FromHours(options.Value.CacheDurationHours);
        }

        public async Task<PokemonDto> GetAsync(string nameOrId, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"pokemon:{nameOrId}";

            if (_cache.TryGetValue(cacheKey, out PokemonDto? cached) && cached is not null)
            {
                return cached;
            }

            PokemonModel model = await _client.GetPokemonAsync(nameOrId, cancellationToken)
                ?? throw new PokemonNotFoundException($"Não existe Pokémon com o nome ou número \"{nameOrId}\".");

            PokemonDto dto = PokemonMapper.ToDto(model);
            _cache.Set(cacheKey, dto, _cacheDuration);

            return dto;
        }
    }
}
