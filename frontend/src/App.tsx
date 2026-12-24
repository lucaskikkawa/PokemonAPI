import { useRef, useState } from "react";
import { getPokemon } from "./api/pokemonApi";
import type { Pokemon } from "./api/types";
import { PokemonCard } from "./components/PokemonCard";
import { SearchBar, type SearchStatus } from "./components/SearchBar";
import { usePokemonNames } from "./hooks/usePokemonNames";

export default function App() {
  const [pokemon, setPokemon] = useState<Pokemon | null>(null);
  const [status, setStatus] = useState<SearchStatus>("idle");
  const [message, setMessage] = useState("Digite um nome ou número e consulte a API.");
  const requestRef = useRef<AbortController | null>(null);
  const { names } = usePokemonNames();

  async function handleSearch(nameOrId: string) {
    if (!nameOrId) {
      setPokemon(null);
      setStatus("error");
      setMessage("Informe o nome ou o número de um Pokémon.");
      return;
    }

    // Cancela a busca anterior, se ainda estiver em andamento.
    requestRef.current?.abort();
    const controller = new AbortController();
    requestRef.current = controller;

    setStatus("loading");
    setMessage(`Buscando ${nameOrId}...`);

    try {
      const data = await getPokemon(nameOrId, controller.signal);
      setPokemon(data);
      setStatus("success");
      setMessage("Pokémon encontrado.");
    } catch (error) {
      if (controller.signal.aborted) {
        return;
      }
      setPokemon(null);
      setStatus("error");
      setMessage(error instanceof Error ? error.message : "Ocorreu um erro inesperado.");
    }
  }

  return (
    <main className="page-shell">
      <section className="hero-card">
        <div className="hero-copy">
          <span className="eyebrow">PokemonAPI</span>
          <h1>Encontre qualquer Pokémon.</h1>
          <p>
            Busque pelo nome ou pelo número da Pokédex, com sugestões de todas as gerações. Os dados
            vêm da API em ASP.NET Core do projeto, que consulta a PokéAPI com cache.
          </p>
        </div>

        <SearchBar
          isLoading={status === "loading"}
          status={status}
          message={message}
          names={names}
          onSearch={handleSearch}
        />
      </section>

      <PokemonCard
        key={pokemon?.id ?? "vazio"}
        pokemon={pokemon}
        isLoading={status === "loading"}
      />
    </main>
  );
}
