using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Dtos;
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
        /// Busca um Pokémon pelo nome ou pelo número da Pokédex.
        /// </summary>
        /// <param name="nameOrId">Nome (ex.: "pikachu") ou número (ex.: 25).</param>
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
            string normalized = nameOrId.Trim().ToLowerInvariant();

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
