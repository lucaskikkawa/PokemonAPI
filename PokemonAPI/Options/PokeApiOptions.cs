namespace PokemonAPI.Options
{
    /// <summary>
    /// Configuração de acesso à PokéAPI, lida da seção "PokeApi" do appsettings.
    /// </summary>
    public class PokeApiOptions
    {
        public const string SectionName = "PokeApi";

        /// <summary>URL base da PokéAPI, terminando em barra.</summary>
        public string BaseUrl { get; set; } = "https://pokeapi.co/api/v2/";

        /// <summary>Por quanto tempo uma resposta fica em cache, em horas.</summary>
        public int CacheDurationHours { get; set; } = 24;
    }
}
