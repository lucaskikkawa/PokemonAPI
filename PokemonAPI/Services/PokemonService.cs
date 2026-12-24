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
        private const string NamesCacheKey = "pokemon-names";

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
                ?? await GetDefaultVarietyAsync(nameOrId, cancellationToken)
                ?? throw new PokemonNotFoundException($"Não existe Pokémon com o nome ou número \"{nameOrId}\".");

            PokemonDto dto = PokemonMapper.ToDto(model);
            _cache.Set(cacheKey, dto, _cacheDuration);

            return dto;
        }

        public async Task<IReadOnlyList<PokemonNameDto>> GetNamesAsync(CancellationToken cancellationToken = default)
        {
            if (_cache.TryGetValue(NamesCacheKey, out IReadOnlyList<PokemonNameDto>? cached) && cached is not null)
            {
                return cached;
            }

            NamedAPIResourceList species = await _client.GetAllSpeciesAsync(cancellationToken);

            IReadOnlyList<PokemonNameDto> names = species.Results
                .Select(r => new PokemonNameDto(ParseIdFromUrl(r.Url), r.Name))
                .Where(n => n.Id > 0)
                .OrderBy(n => n.Id)
                .ToList();

            _cache.Set(NamesCacheKey, names, _cacheDuration);

            return names;
        }

        /// <summary>
        /// Alguns nomes de espécie não existem em /pokemon (ex.: "deoxys" é "deoxys-normal").
        /// Nesses casos, busca a espécie e usa a variedade padrão.
        /// </summary>
        private async Task<PokemonModel?> GetDefaultVarietyAsync(string nameOrId, CancellationToken cancellationToken)
        {
            PokemonSpeciesModel? species = await _client.GetSpeciesAsync(nameOrId, cancellationToken);

            string? defaultVariety = species?.Varieties
                .FirstOrDefault(v => v.IsDefault)?.Pokemon?.Name;

            if (string.IsNullOrEmpty(defaultVariety) || defaultVariety == nameOrId)
            {
                return null;
            }

            return await _client.GetPokemonAsync(defaultVariety, cancellationToken);
        }

        /// <summary>Extrai o número do fim de uma URL como ".../pokemon-species/25/".</summary>
        internal static int ParseIdFromUrl(string url)
        {
            string last = url.TrimEnd('/').Split('/').LastOrDefault() ?? string.Empty;
            return int.TryParse(last, out int id) ? id : 0;
        }
    }
}
