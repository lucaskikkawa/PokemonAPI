# Imagem da API. Build a partir da raiz do repositório:
#   docker build -f PokemonAPI/Dockerfile -t pokemonapi-api .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1

# Restaura primeiro, só com o .csproj, para aproveitar o cache de camadas.
COPY global.json ./
COPY PokemonAPI/PokemonAPI.csproj PokemonAPI/
RUN dotnet restore PokemonAPI/PokemonAPI.csproj

COPY PokemonAPI/ PokemonAPI/
RUN dotnet publish PokemonAPI/PokemonAPI.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Usuário sem privilégios que já vem na imagem oficial.
USER $APP_UID

# A imagem não tem curl; o bash consegue fazer a requisição pelo /dev/tcp.
HEALTHCHECK --interval=15s --timeout=3s --start-period=10s --retries=3 \
    CMD ["bash", "-c", "exec 3<>/dev/tcp/127.0.0.1/8080 && printf 'GET /health HTTP/1.1\\r\\nHost: localhost\\r\\nConnection: close\\r\\n\\r\\n' >&3 && grep -q Healthy <&3"]

ENTRYPOINT ["dotnet", "PokemonAPI.dll"]
