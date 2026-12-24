namespace PokemonAPI.Models
{
    /// <summary>
    /// Parte da resposta de GET /pokemon-species/{nome} usada para achar a variedade padrão.
    /// </summary>
    public class PokemonSpeciesModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PokemonSpeciesVariety> Varieties { get; set; } = [];
    }

    public class PokemonSpeciesVariety
    {
        public bool IsDefault { get; set; }
        public NamedAPIResource? Pokemon { get; set; }
    }

    /// <summary>
    /// Resposta paginada da PokéAPI (ex.: GET /pokemon-species?limit=...).
    /// </summary>
    public class NamedAPIResourceList
    {
        public int Count { get; set; }
        public List<NamedAPIResource> Results { get; set; } = [];
    }
}
