using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Services.Exceptions;

namespace PokemonAPI.Errors
{
    /// <summary>
    /// Converte as exceções conhecidas em respostas ProblemDetails (RFC 9457).
    /// Exceções desconhecidas seguem para o tratamento padrão (500).
    /// </summary>
    public class ApiExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetails;
        private readonly ILogger<ApiExceptionHandler> _logger;

        public ApiExceptionHandler(IProblemDetailsService problemDetails, ILogger<ApiExceptionHandler> logger)
        {
            _problemDetails = problemDetails;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            (int status, string title)? mapped = exception switch
            {
                PokemonNotFoundException => (StatusCodes.Status404NotFound, "Pokémon não encontrado"),
                PokeApiUnavailableException => (StatusCodes.Status502BadGateway, "PokéAPI indisponível"),
                _ => null
            };

            if (mapped is null)
            {
                return false;
            }

            if (exception is PokeApiUnavailableException)
            {
                _logger.LogWarning(exception, "Falha ao consultar a PokéAPI");
            }

            httpContext.Response.StatusCode = mapped.Value.status;

            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = mapped.Value.status,
                    Title = mapped.Value.title,
                    Detail = exception.Message
                }
            });
        }
    }
}
