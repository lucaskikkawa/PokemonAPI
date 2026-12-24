using Microsoft.Extensions.Options;
using PokemonAPI.Clients;
using PokemonAPI.Errors;
using PokemonAPI.Options;
using PokemonAPI.Services;
using PokemonAPI.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "Frontend";

builder.Services
    .AddOptions<PokeApiOptions>()
    .Bind(builder.Configuration.GetSection(PokeApiOptions.SectionName))
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "PokeApi:BaseUrl precisa ser uma URL absoluta.")
    .Validate(o => o.CacheDurationHours > 0, "PokeApi:CacheDurationHours precisa ser maior que zero.")
    .ValidateOnStart();

builder.Services
    .AddHttpClient<IPokeApiClient, PokeApiClient>((services, client) =>
    {
        PokeApiOptions options = services.GetRequiredService<IOptions<PokeApiOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseUrl);
    })
    .AddStandardResilienceHandler();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPokemonService, PokemonService>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    string[] origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    options.AddPolicy(FrontendCorsPolicy, policy => policy.WithOrigins(origins).AllowAnyHeader().WithMethods("GET"));
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Atrás de um proxy (Nginx no Docker Compose), o HTTPS fica no proxy: desligue com UseHttpsRedirection=false.
if (!app.Environment.IsDevelopment() && app.Configuration.GetValue("UseHttpsRedirection", true))
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseCors(FrontendCorsPolicy);

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "PokemonAPI v1");
    options.DocumentTitle = "PokemonAPI";
});

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

/// <summary>Exposto para os testes de integração (WebApplicationFactory).</summary>
public partial class Program
{
}
