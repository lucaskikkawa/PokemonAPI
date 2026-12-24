# PokemonAPI

[![CI](https://github.com/lucaskikkawa/PokemonAPI/actions/workflows/ci.yml/badge.svg)](https://github.com/lucaskikkawa/PokemonAPI/actions/workflows/ci.yml)

Aplicação full stack para buscar qualquer Pokémon: uma **API em ASP.NET Core (.NET 10)** que consulta a [PokéAPI](https://pokeapi.co/) com cache e resiliência, e um **front em React + TypeScript** com busca por sugestão, arte oficial, status e o grito do Pokémon.

## Funcionalidades

- **Busca por nome ou número**, com dados, tipos, habilidades, status base e arte oficial.
- **Sugestão de nomes de todas as gerações** enquanto você digita, tolerante a erro de digitação ("pikachi" sugere Pikachu) e navegável pelo teclado.
- **Grito do Pokémon**: toca o grito atual e, se o navegador não conseguir, o dos jogos antigos.
- Nomes digitados de qualquer jeito funcionam: `Mr. Mime`, `Nidoran♀`, `Flabébé`, `025`, e nomes de espécie como `deoxys` viram a forma padrão.

## Stack

| Camada | Tecnologia |
| --- | --- |
| API | ASP.NET Core (.NET 10), `HttpClient` tipado, `IMemoryCache`, `Microsoft.Extensions.Http.Resilience` (Polly), `System.Text.Json` |
| Documentação | OpenAPI nativo do ASP.NET Core + Swagger UI |
| Front-end | React 18, TypeScript estrito, Vite, Fuse.js, CSS próprio por componente |
| Testes | xUnit, Moq e `WebApplicationFactory` na API; Vitest e Testing Library no front |
| Qualidade | ESLint, Prettier, build da API com avisos tratados como erro |
| Infra | Docker (multi-stage), Docker Compose, Nginx, GitHub Actions |

## Arquitetura

```mermaid
flowchart LR
    U[Navegador] --> W[Front React<br/>Nginx]
    W -- "/api" --> A[PokemonAPI<br/>ASP.NET Core]
    A --> C[(Cache em memória)]
    A -- "HttpClient tipado<br/>retry, timeout, circuit breaker" --> P[PokéAPI]
```

Dentro da API, cada camada tem uma responsabilidade:

- `Controllers/` valida e normaliza a entrada e devolve DTOs.
- `Services/` aplica o cache, resolve espécie para variedade padrão e converte o modelo da PokéAPI no DTO.
- `Clients/` fala com a PokéAPI e transforma falhas de rede em erros da aplicação.
- `Errors/` converte erros em respostas [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) (400, 404 e 502).

## Como rodar

### Com Docker (mais simples)

Precisa só do Docker.

```bash
docker compose up --build
```

- Aplicação: http://localhost:8080
- Swagger: http://localhost:8080/swagger
- Health check: http://localhost:8080/health

### Localmente

Precisa do [.NET SDK 10](https://dotnet.microsoft.com/download) e do Node.js 22.

```bash
# API em http://localhost:5062 (Swagger em /swagger)
cd PokemonAPI
dotnet run --launch-profile http
```

```bash
# Front em http://127.0.0.1:5173 (o Vite repassa /api para a API)
cd frontend
npm ci
npm run dev
```

Para apontar o front para outra API, copie `frontend/.env.example` para `frontend/.env` e preencha `VITE_API_URL`.

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/pokemon/{nomeOuNumero}` | Dados de um Pokémon. 400 para entrada inválida, 404 se não existe, 502 se a PokéAPI falhar. |
| GET | `/api/pokemon/names` | Lista de todas as espécies (`id` e `name`), para a sugestão de busca. |
| GET | `/health` | Health check. |
| GET | `/openapi/v1.json` | Documento OpenAPI. |

Exemplo de resposta de `GET /api/pokemon/pikachu`:

```json
{
  "id": 25,
  "name": "pikachu",
  "baseExperience": 112,
  "heightMeters": 0.4,
  "weightKilograms": 6.0,
  "types": ["electric"],
  "stats": [{ "name": "hp", "baseValue": 35 }, { "name": "speed", "baseValue": 90 }],
  "abilities": [{ "name": "static", "isHidden": false }, { "name": "lightning-rod", "isHidden": true }],
  "artworkUrl": "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/25.png",
  "cries": {
    "latest": "https://raw.githubusercontent.com/PokeAPI/cries/main/cries/pokemon/latest/25.ogg",
    "legacy": "https://raw.githubusercontent.com/PokeAPI/cries/main/cries/pokemon/legacy/25.ogg"
  }
}
```

## Testes

```bash
# API: unitários e de integração (nenhum teste acessa a rede)
dotnet test PokemonAPI/PokemonAPI.sln

# Front: testes, lint, formatação e tipos
cd frontend
npm test
npm run lint
npm run format:check
npm run typecheck
```

Os testes da API usam respostas da PokéAPI gravadas em `PokemonAPI.Tests/Fixtures`, então rodam rápido e não dependem da disponibilidade da PokéAPI. O CI roda tudo isso a cada push e pull request, e também constrói as imagens Docker.

## Decisões técnicas

- **API própria entre o front e a PokéAPI.** O front recebe só o que usa (a resposta da PokéAPI traz centenas de golpes), e a API concentra cache, resiliência e tratamento de erro.
- **Cache em memória de 24 horas.** Dados de Pokémon praticamente não mudam; a lista de nomes também fica guardada no navegador por 7 dias.
- **Resiliência com o handler padrão do .NET** (retry com backoff, timeout e circuit breaker). Falhas da PokéAPI viram 502 com ProblemDetails, nunca um 500 genérico.
- **Normalização da entrada no servidor**, para que `Mr. Mime` e `mr-mime` levem ao mesmo Pokémon, e **resolução de espécie para variedade padrão** (`deoxys` → `deoxys-normal`).
- **Busca aproximada no front** com Fuse.js sobre a lista completa, sem uma chamada à API por tecla.
- **Acessibilidade**: busca no padrão combobox do WAI-ARIA, barras de status com `role="meter"` e animações que respeitam `prefers-reduced-motion`.
- **Sem banco de dados na 1.0**: nada precisa ser persistido ainda (ver o [roadmap](docs/ROADMAP.md)).

## Estrutura do repositório

```
PokemonAPI/          API ASP.NET Core (Controllers, Services, Clients, Dtos, Mapping, Errors)
PokemonAPI.Tests/    Testes xUnit (unitários, integração e fixtures)
frontend/            React + TypeScript + Vite
docs/ROADMAP.md      Marcos da 1.0 e próximos passos
docker-compose.yml   API + front com um comando
.github/workflows/   CI
```

## Licença

[MIT](LICENSE)
