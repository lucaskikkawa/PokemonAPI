namespace PokemonAPI.Dtos
{
    /// <summary>
    /// Item da lista de nomes usada na sugestão de busca.
    /// </summary>
    /// <param name="Id">Número na Pokédex nacional.</param>
    /// <param name="Name">Nome da espécie, como na PokéAPI (ex.: "mr-mime").</param>
    public record PokemonNameDto(int Id, string Name);
}
