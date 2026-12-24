# Fixtures

Respostas da PokéAPI usadas nos testes, para que nenhum teste dependa da rede.

Os arquivos seguem a estrutura da resposta real de `GET /api/v2/pokemon/{nome}` e `GET /api/v2/pokemon-species/...`, mas foram reduzidos à mão (por exemplo, só um golpe em `moves`). Para atualizar com uma resposta completa:

```bash
curl -s https://pokeapi.co/api/v2/pokemon/pikachu/ > pokemon-pikachu.json
```
