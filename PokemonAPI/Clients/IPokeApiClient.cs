using PokemonAPI.Models;

namespace PokemonAPI.Clients
{
    /// <summary>
    /// Acesso à PokéAPI. Não faz cache: isso fica na camada de serviço.
    /// </summary>
    public interface IPokeApiClient
    {
        /// <summary>
        /// Busca um Pokémon pelo nome ou número. Retorna null quando a PokéAPI responde 404.
        /// </summary>
        Task<PokemonModel?> GetPokemonAsync(string nameOrId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Busca uma espécie pelo nome ou número. Retorna null quando a PokéAPI responde 404.
        /// </summary>
        Task<PokemonSpeciesModel?> GetSpeciesAsync(string nameOrId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lista todas as espécies de todas as gerações.
        /// </summary>
        Task<NamedAPIResourceList> GetAllSpeciesAsync(CancellationToken cancellationToken = default);
    }
}
