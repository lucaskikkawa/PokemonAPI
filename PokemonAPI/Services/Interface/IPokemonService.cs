using PokemonAPI.Dtos;

namespace PokemonAPI.Services.Interface
{
    public interface IPokemonService
    {
        /// <summary>
        /// Busca um Pokémon pelo nome ou número, usando cache.
        /// </summary>
        /// <exception cref="Exceptions.PokemonNotFoundException">O Pokémon não existe.</exception>
        /// <exception cref="Exceptions.PokeApiUnavailableException">A PokéAPI falhou.</exception>
        Task<PokemonDto> GetAsync(string nameOrId, CancellationToken cancellationToken = default);
    }
}
