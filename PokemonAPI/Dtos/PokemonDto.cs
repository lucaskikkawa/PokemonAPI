namespace PokemonAPI.Dtos
{
    /// <summary>
    /// Dados de um Pokémon no formato que o front usa.
    /// </summary>
    /// <param name="Id">Número na Pokédex nacional.</param>
    /// <param name="Name">Nome em minúsculas, como na PokéAPI (ex.: "pikachu").</param>
    /// <param name="BaseExperience">Experiência base; pode faltar em algumas formas.</param>
    /// <param name="HeightMeters">Altura em metros.</param>
    /// <param name="WeightKilograms">Peso em quilogramas.</param>
    /// <param name="Types">Tipos, na ordem oficial (primário primeiro).</param>
    /// <param name="Stats">Status base.</param>
    /// <param name="Abilities">Habilidades, incluindo a oculta.</param>
    /// <param name="ArtworkUrl">URL da arte oficial, ou do sprite padrão quando não há arte.</param>
    /// <param name="Cries">URLs do grito.</param>
    public record PokemonDto(
        int Id,
        string Name,
        int? BaseExperience,
        decimal HeightMeters,
        decimal WeightKilograms,
        IReadOnlyList<string> Types,
        IReadOnlyList<PokemonStatDto> Stats,
        IReadOnlyList<PokemonAbilityDto> Abilities,
        string? ArtworkUrl,
        PokemonCriesDto Cries);

    /// <param name="Name">Nome do status (ex.: "hp", "special-attack").</param>
    /// <param name="BaseValue">Valor base.</param>
    public record PokemonStatDto(string Name, int BaseValue);

    /// <param name="Name">Nome da habilidade.</param>
    /// <param name="IsHidden">Se é a habilidade oculta.</param>
    public record PokemonAbilityDto(string Name, bool IsHidden);

    /// <param name="Latest">Grito atual (.ogg).</param>
    /// <param name="Legacy">Grito dos jogos antigos (.ogg); nem todo Pokémon tem.</param>
    public record PokemonCriesDto(string? Latest, string? Legacy);
}
