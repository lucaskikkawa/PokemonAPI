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
    }
}
