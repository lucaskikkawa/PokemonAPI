# Changelog

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/). O projeto segue [versionamento semântico](https://semver.org/lang/pt-BR/).

## [1.0.0] - 2026-12-24

### Adicionado

- Rota `GET /api/pokemon/{nomeOuNumero}` com DTO enxuto: tipos, status base, habilidades, arte oficial e gritos.
- Rota `GET /api/pokemon/names` com todas as espécies de todas as gerações.
- Cache em memória, `HttpClient` tipado com retry, timeout e circuit breaker.
- Erros em ProblemDetails (400, 404 e 502), Swagger UI e health check.
- Normalização da entrada (`Mr. Mime`, `Nidoran♀`, `Flabébé`, `025`) e resolução de espécie para variedade padrão.
- Front em React + TypeScript: busca com sugestão de nomes (Fuse.js), combobox acessível, card com arte, tipos, status animados e botão do grito.
- Testes: xUnit, Moq e `WebApplicationFactory` na API; Vitest e Testing Library no front.
- ESLint, Prettier, Docker, Docker Compose e CI no GitHub Actions.

### Alterado

- Migração de .NET 8 para .NET 10 (LTS) e de Newtonsoft.Json para `System.Text.Json`.
- Front migrado de JavaScript para TypeScript, com o CSS dividido por componente.

### Removido

- Template MVC (HomeController, Views, wwwroot) e os pacotes `Microsoft.AspNetCore.Http 2.2.2` e `Microsoft.AspNetCore.Mvc.Core 2.2.5`.
- Pastas `bin/` e `obj/` do controle de versão.

## [0.1.0] - 2026-04-14

### Adicionado

- Busca de Pokémon pelo nome (`/api/pokemon/getbyname`) e primeira versão do front em React.
