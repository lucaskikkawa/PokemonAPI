using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Dtos;
using PokemonAPI.Services;
using PokemonAPI.Services.Interface;

namespace PokemonAPI.Controllers
{
    [Route("api/pokemon")]
    [ApiController]
    [Produces("application/json")]
    public partial class PokemonController : ControllerBase
    {
        private readonly IPokemonService _pokemonService;

        public PokemonController(IPokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        /// <summary>
        /// Lista os nomes de todas as espécies, de todas as gerações, para a sugestão de busca.
        /// </summary>
        /// <param name="cancellationToken">Cancelamento da requisição.</param>
        /// <response code="200">Lista ordenada pelo número da Pokédex.</response>
        /// <response code="502">A PokéAPI falhou.</response>
        [HttpGet("names")]
        [ResponseCache(Duration = 86400)]
        [ProducesResponseType<IReadOnlyList<PokemonNameDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
        public async Task<ActionResult<IReadOnlyList<PokemonNameDto>>> GetNames(CancellationToken cancellationToken)
        {
            return Ok(await _pokemonService.GetNamesAsync(cancellationToken));
        }

        /// <summary>
        /// Busca um Pokémon pelo nome ou pelo número da Pokédex.
        /// </summary>
        /// <param name="nameOrId">Nome (ex.: "pikachu", "Mr. Mime", "deoxys") ou número (ex.: 25).</param>
        /// <param name="cancellationToken">Cancelamento da requisição.</param>
        /// <response code="200">Pokémon encontrado.</response>
        /// <response code="400">Nome ou número inválido.</response>
        /// <response code="404">Pokémon não existe.</response>
        /// <response code="502">A PokéAPI falhou.</response>
        [HttpGet("{nameOrId}")]
        [ProducesResponseType<PokemonDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
        public async Task<ActionResult<PokemonDto>> Get(string nameOrId, CancellationToken cancellationToken)
        {
            string normalized = PokemonNameNormalizer.Normalize(nameOrId);

            if (!ValidNameOrId().IsMatch(normalized))
            {
                ModelState.AddModelError(nameof(nameOrId), "Use só letras, números e hífen (até 50 caracteres).");
                return ValidationProblem(ModelState);
            }

            return Ok(await _pokemonService.GetAsync(normalized, cancellationToken));
        }

        [GeneratedRegex("^[a-z0-9-]{1,50}$")]
        private static partial Regex ValidNameOrId();
    }
}
