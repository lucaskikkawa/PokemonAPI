# Roadmap do PokemonAPI até a 1.0

Este documento descreve como o PokemonAPI sai de um template vazio e chega a uma versão 1.0 pronta para portfólio: uma aplicação full stack que busca Pokémon pela PokéAPI, com API própria, front-end moderno, testes, documentação, Docker e integração contínua.

> Última revisão: 13/12/2026. O desenvolvimento é local nesta fase; deploy público fica para depois da 1.0.

## Onde o projeto está hoje

| Item | Situação |
| --- | --- |
| Código | Template padrão do ASP.NET Core MVC (HomeController, Views, Bootstrap/jQuery). Nenhum código de Pokémon. |
| Histórico | 5 commits de 23/08/2024, só a branch `main`. |
| Dependências | `Microsoft.AspNetCore.Http 2.2.2` e `Microsoft.AspNetCore.Mvc.Core 2.2.5`, pacotes da era 2.x que não são necessários e conflitam com o framework moderno. |
| Repositório | 28 dos 107 arquivos versionados estão em `bin/` e `obj/`, porque o `.gitignore` não é o padrão do .NET. |
| Framework | `net8.0`. O suporte do .NET 8 terminou em 10/11/2026, então a 1.0 migra para o **.NET 10 (LTS)**. |
| README | Promete Vue.js, SQL Server, Swagger e testes, mas nada disso existe ainda; "Instruções de Uso" está vazio. |

## Escopo da 1.0

**Funcionalidades**
- Buscar um Pokémon pelo nome ou número e ver os dados principais (tipos, status base, altura, peso, habilidades) com a arte oficial.
- Sugestão de nomes enquanto digita, com busca aproximada que tolera erros de digitação, cobrindo todas as gerações.
- Tocar o grito (cry) do Pokémon.

**Engenharia**
- API própria em ASP.NET Core que conversa com a PokéAPI, com cache e política de retry.
- Testes unitários e de integração na API, e testes no front-end.
- Documentação OpenAPI com Swagger UI.
- Docker Compose subindo API e front com um comando.
- GitHub Actions rodando build e testes a cada push e pull request.
- README completo, com GIF, diagrama da arquitetura e instruções para rodar.

**Fora da 1.0** (ver [Depois da 1.0](#depois-da-10)): banco de dados, comparação, calculadora de tipos, time favorito, recurso com IA e demo no ar.

## Stack

| Camada | Tecnologia |
| --- | --- |
| API | ASP.NET Core (.NET 10) Web API, `HttpClient` tipado, `IMemoryCache`, resiliência com `Microsoft.Extensions.Http.Resilience` (Polly v8) |
| Documentação | OpenAPI nativo (`Microsoft.AspNetCore.OpenApi`) + Swagger UI |
| Front-end | Vue 3 + TypeScript + Vite, Tailwind CSS, Fuse.js |
| Testes | xUnit + Moq, `WebApplicationFactory` para integração, Vitest + Vue Test Utils no front |
| Infra | Docker (multi-stage), Docker Compose, GitHub Actions |

## Estrutura alvo do repositório

```
PokemonAPI/
├─ src/
│  ├─ PokemonApi.Api/            # endpoints, OpenAPI, configuração, DI
│  ├─ PokemonApi.Core/           # modelos de domínio, DTOs, interfaces, regras
│  └─ PokemonApi.Infrastructure/ # cliente da PokéAPI, cache, resiliência
├─ tests/
│  ├─ PokemonApi.UnitTests/
│  └─ PokemonApi.IntegrationTests/
├─ web/                          # Vue 3 + Vite
├─ docs/                         # ROADMAP.md, decisões, imagens do README
├─ .github/workflows/ci.yml
├─ docker-compose.yml
└─ PokemonApi.sln
```

## Como trabalhar neste roadmap

- **Um marco por branch e por pull request.** Nome da branch: `feat/0.x-descricao` ou `chore/0.x-descricao`.
- **Commits no padrão Conventional Commits** (`feat:`, `fix:`, `chore:`, `test:`, `docs:`).
- **Testes nascem junto com o código** de cada marco; o marco só fecha com tudo verde.
- **Nenhum teste chama a PokéAPI de verdade.** As respostas ficam gravadas em arquivos JSON em `tests/**/Fixtures`, o que deixa os testes rápidos e estáveis.
- **Modelo sugerido no Claude Code:** Haiku para trabalho mecânico, Sonnet para a maior parte das features, Opus só para arquitetura e partes delicadas. Cada marco abaixo indica qual usar.

---

## 0.1 — Limpeza e base do repositório

**Objetivo:** deixar o repositório limpo e com a estrutura certa antes de escrever qualquer feature.

**Itens**
- Trocar o `.gitignore` pelo padrão do .NET (`dotnet new gitignore`) e acrescentar as regras de Node (`node_modules/`, `dist/`).
- Remover `bin/` e `obj/` do controle de versão (`git rm -r --cached`).
- Remover o template MVC: `HomeController`, `Views/`, `Models/ErrorViewModel.cs`, `wwwroot/` com Bootstrap e jQuery.
- Remover os pacotes `Microsoft.AspNetCore.Http 2.2.2` e `Microsoft.AspNetCore.Mvc.Core 2.2.5`.
- Criar a estrutura alvo: solution na raiz, `src/` com os três projetos, `tests/` com os dois projetos de teste, todos em `net10.0`.
- Adicionar `global.json` fixando o SDK, `.editorconfig` e `Directory.Build.props` (nullable, warnings como erro, versão da linguagem).

**Pronto quando**
- `git ls-files` não lista nada em `bin/` ou `obj/`.
- `dotnet build` e `dotnet test` passam na raiz sem avisos.
- A API sobe e responde em `GET /health`.

**Modelo sugerido:** Haiku para a limpeza; Sonnet para montar a solution e os projetos.

---

## 0.2 — Arquitetura da API e cliente da PokéAPI

**Objetivo:** ter a base da API pronta: cliente da PokéAPI resiliente, cache, erros padronizados e documentação.

**Itens**
- `IPokeApiClient` em Core e `PokeApiClient` em Infrastructure, como `HttpClient` tipado com `BaseAddress` configurável em `appsettings.json`.
- Resiliência com `AddStandardResilienceHandler` (retry com backoff, timeout e circuit breaker), com valores em configuração.
- Cache com `IMemoryCache` atrás de uma interface, com tempo de expiração configurável. Dados de Pokémon praticamente não mudam, então o cache pode ser longo.
- Erros no formato `ProblemDetails` (RFC 9457): 404 quando o Pokémon não existe, 502/503 quando a PokéAPI falha.
- OpenAPI nativo com Swagger UI em `/swagger`, com descrições e exemplos de resposta.
- Health check em `/health`, CORS liberado só para o front local, logs estruturados com `ILogger`.

**Pronto quando**
- Testes unitários cobrem o cliente com `HttpMessageHandler` falso: sucesso, 404, falha transitória com retry e acerto de cache.
- O Swagger abre e documenta os endpoints existentes.

**Modelo sugerido:** Opus para desenhar as camadas e as interfaces; Sonnet para implementar.

---

## 0.3 — Endpoints de Pokémon

**Objetivo:** expor os dados que o front precisa, já no formato que ele vai usar.

**Itens**
- `GET /api/pokemon/{nomeOuId}` retornando um DTO enxuto: id, nome, tipos, status base, altura, peso, habilidades, URL da arte oficial (`sprites.other.official-artwork.front_default`) e URLs do grito (`cries.latest` e `cries.legacy`).
- `GET /api/pokemon/names` retornando a lista de nomes de todas as gerações para o autocomplete, com cache longo e cabeçalho `Cache-Control`.
- A lista vem de `/pokemon-species`, para não repetir formas alternativas. Atenção: alguns nomes de espécie não batem com o nome em `/pokemon` (ex.: `deoxys` → `deoxys-normal`), então a busca resolve a espécie e usa a variedade padrão.
- Normalizar a entrada (caixa, espaços, acentos) e validar o parâmetro.

**Pronto quando**
- Testes unitários do mapeamento usam respostas reais gravadas em JSON (pelo menos um Pokémon comum, um com forma alternativa e um sem grito legado).
- Testes de integração com `WebApplicationFactory` cobrem 200, 404 e falha da PokéAPI, com o cliente HTTP substituído.

**Modelo sugerido:** Sonnet. Use Opus só se a resolução espécie → variedade ficar confusa.

---

## 0.4 — Base do front-end

**Objetivo:** ter o projeto Vue rodando, conversando com a API e com o padrão visual definido.

**Itens**
- Criar `web/` com Vite, Vue 3 e TypeScript em modo estrito.
- Tailwind CSS com uma paleta própria e as cores dos 18 tipos.
- Proxy do Vite para a API em desenvolvimento e URL da API por variável de ambiente.
- Camada de acesso à API tipada (`src/api/`), com tipos espelhando os DTOs.
- ESLint, Prettier e Vitest configurados, com scripts `lint`, `test` e `build`.
- Layout base: cabeçalho, área de busca, área de resultado, modo escuro.

**Pronto quando**
- `npm run lint`, `npm run test` e `npm run build` passam.
- A tela chama `GET /health` da API e mostra que a conexão funciona.

**Modelo sugerido:** Sonnet.

---

## 0.5 — Busca com sugestão de nomes

**Objetivo:** a busca que o usuário vê primeiro, rápida e agradável de usar.

**Itens**
- Carregar a lista de nomes uma vez e guardar em memória (e em `localStorage` com validade).
- Busca aproximada com Fuse.js, com debounce, tolerando erros de digitação.
- Lista de sugestões navegável por teclado (setas, Enter, Esc) e com mouse.
- Acessibilidade no padrão combobox do WAI-ARIA (`role="combobox"`, `aria-expanded`, `aria-activedescendant`).
- Buscar também pelo número da Pokédex.

**Pronto quando**
- Testes do Vitest cobrem o filtro, a navegação por teclado e a seleção.
- Digitar "pikachi" sugere Pikachu.

**Modelo sugerido:** Sonnet.

---

## 0.6 — Card do Pokémon e grito

**Objetivo:** mostrar o resultado com boa experiência e animações discretas.

**Itens**
- Card com arte oficial, número, nome, tipos com suas cores, altura e peso.
- Barras de status base animadas.
- Botão para tocar o grito, usando `cries.latest` e caindo para `cries.legacy`; estado visual enquanto toca e tratamento quando não há áudio. Os arquivos são `.ogg`, então vale conferir a reprodução no Safari.
- Estados de carregamento (skeleton), não encontrado e erro da API.
- Transições suaves entre resultados, respeitando `prefers-reduced-motion`.
- Layout responsivo do celular ao desktop.

**Pronto quando**
- Testes de componente cobrem os estados de sucesso, carregando, não encontrado e erro.
- Fluxo completo funciona: digitar, escolher a sugestão, ver o card, ouvir o grito.

**Modelo sugerido:** Sonnet.

---

## 0.7 — Docker e integração contínua

**Objetivo:** qualquer pessoa sobe o projeto com um comando e cada mudança é verificada automaticamente.

**Itens**
- `Dockerfile` multi-stage da API (SDK para build, imagem `aspnet` enxuta para rodar, usuário não root).
- `Dockerfile` do front: build com Node e entrega com Nginx.
- `docker-compose.yml` subindo os dois, com health check da API.
- Workflow `ci.yml` no GitHub Actions com dois jobs: .NET (restore, build, test, cobertura) e front (install, lint, test, build), com cache de dependências.
- Badge de status do CI no README.

**Pronto quando**
- `docker compose up` sobe tudo e a aplicação funciona em `http://localhost:8080`.
- O CI fica verde num pull request.

**Modelo sugerido:** Sonnet; Haiku para badge e ajustes pequenos.

---

## 0.8 — README e acabamento

**Objetivo:** deixar o repositório pronto para um recrutador entender em dois minutos.

**Itens**
- README reescrito: o que é, GIF da busca, stack, diagrama da arquitetura em Mermaid, como rodar (Docker e local), como testar, decisões técnicas e link para este roadmap.
- `CHANGELOG.md` a partir dos commits.
- Revisão final: remover código morto, conferir avisos do compilador e do linter, conferir textos da interface.
- Descrição, tópicos e site do repositório preenchidos no GitHub.

**Pronto quando**
- Uma pessoa que nunca viu o projeto consegue rodá-lo seguindo só o README.

**Modelo sugerido:** Sonnet para o README; Haiku para o changelog e a revisão de textos.

---

## 1.0 — Lançamento

- Merge do último marco na `main`, tag `v1.0.0` e GitHub Release com as notas.
- Todos os critérios de "pronto" acima atendidos e CI verde.

## Depois da 1.0

| Versão | Ideia | O que mostra |
| --- | --- | --- |
| 1.1 | Comparar dois Pokémon lado a lado com gráfico de status | Lógica de comparação e visualização de dados |
| 1.2 | Calculadora de tipos: fraquezas e resistências de um time | Regras de negócio bem testadas |
| 1.3 | Time favorito com até 6 Pokémon salvo em banco (EF Core) | Persistência, migrações, CRUD |
| 1.4 | "Descreva um Pokémon e eu adivinho" com um LLM | Integração com IA, prompts, tratamento de custo e erro |
| 1.5 | Demo pública no ar | Deploy e observabilidade |
