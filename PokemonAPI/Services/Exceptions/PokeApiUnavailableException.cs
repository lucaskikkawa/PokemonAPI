namespace PokemonAPI.Services.Exceptions
{
    /// <summary>
    /// A PokéAPI falhou, demorou demais ou respondeu algo inesperado. Vira 502 na API.
    /// </summary>
    public class PokeApiUnavailableException : Exception
    {
        public PokeApiUnavailableException(string message) : base(message)
        {
        }

        public PokeApiUnavailableException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
