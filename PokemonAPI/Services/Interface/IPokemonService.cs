using PokemonAPI.Dtos;

namespace PokemonAPI.Services.Interface
{
    public interface IPokemonService
    {
        /// <summary>
        /// Busca um Pokémon pelo nome ou número, usando cache. Aceita nome de espécie
        /// (ex.: "deoxys") e resolve para a variedade padrão (ex.: "deoxys-normal").
        /// </summary>
        /// <exception cref="Exceptions.PokemonNotFoundException">O Pokémon não existe.</exception>
        /// <exception cref="Exceptions.PokeApiUnavailableException">A PokéAPI falhou.</exception>
        Task<PokemonDto> GetAsync(string nameOrId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lista os nomes de todas as espécies, de todas as gerações, ordenados pelo número da Pokédex.
        /// </summary>
        /// <exception cref="Exceptions.PokeApiUnavailableException">A PokéAPI falhou.</exception>
        Task<IReadOnlyList<PokemonNameDto>> GetNamesAsync(CancellationToken cancellationToken = default);
    }
}
