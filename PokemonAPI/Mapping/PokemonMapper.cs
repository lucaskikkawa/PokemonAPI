using PokemonAPI.Dtos;
using PokemonAPI.Models;

namespace PokemonAPI.Mapping
{
    /// <summary>
    /// Converte a resposta completa da PokéAPI no DTO enxuto da API.
    /// </summary>
    public static class PokemonMapper
    {
        private const string OfficialArtworkKey = "official-artwork";

        public static PokemonDto ToDto(PokemonModel model)
        {
            string? artwork = null;
            if (model.Sprites?.Other is { } other
                && other.TryGetValue(OfficialArtworkKey, out PokemonSpritesSet? officialArtwork))
            {
                artwork = officialArtwork?.FrontDefault;
            }

            artwork ??= model.Sprites?.FrontDefault;

            return new PokemonDto(
                Id: model.Id,
                Name: model.Name,
                BaseExperience: model.BaseExperience,
                // A PokéAPI usa decímetros e hectogramas.
                HeightMeters: model.Height / 10m,
                WeightKilograms: model.Weight / 10m,
                Types: model.Types
                    .OrderBy(t => t.Slot)
                    .Select(t => t.Type?.Name)
                    .OfType<string>()
                    .ToList(),
                Stats: model.Stats
                    .Where(s => s.Stat is not null)
                    .Select(s => new PokemonStatDto(s.Stat!.Name, s.BaseStat))
                    .ToList(),
                Abilities: model.Abilities
                    .OrderBy(a => a.Slot)
                    .Where(a => a.Ability is not null)
                    .Select(a => new PokemonAbilityDto(a.Ability!.Name, a.IsHidden))
                    .ToList(),
                ArtworkUrl: artwork,
                Cries: new PokemonCriesDto(model.Cries?.Latest, model.Cries?.Legacy));
        }
    }
}
