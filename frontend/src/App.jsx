import { useState } from "react";
import { getPokemon } from "./api";


export default function App() {
  const [name, setName] = useState("");
  const [pokemon, setPokemon] = useState(null);
  const [status, setStatus] = useState({
    type: "idle",
    message: "Digite um nome e consulte a API."
  });
  const [isLoading, setIsLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    const trimmedName = name.trim();
    if (!trimmedName) {
      setStatus({
        type: "error",
        message: "Informe o nome de um pokemon para realizar a busca."
      });
      setPokemon(null);
      return;
    }

    setIsLoading(true);
    setStatus({
      type: "loading",
      message: `Buscando ${trimmedName}...`
    });

    try {
      const data = await getPokemon(trimmedName);
      setPokemon(data);
      setStatus({
        type: "success",
        message: "Pokemon encontrado com sucesso."
      });
    } catch (error) {
      setPokemon(null);
      setStatus({
        type: "error",
        message: error.message
      });
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <main className="page-shell">
      <section className="hero-card">
        <div className="hero-copy">
          <span className="eyebrow">PokemonAPI + React</span>
          <h1>Base pronta para evoluir o front-end.</h1>
          <p>
            Esta interface React consome o endpoint existente do backend ASP.NET
            e deixa o fluxo preparado para desenvolvimento incremental.
          </p>
        </div>

        <form className="search-panel" onSubmit={handleSubmit}>
          <label className="field-label" htmlFor="pokemon-name">
            Nome do pokemon
          </label>
          <div className="field-row">
            <input
              id="pokemon-name"
              name="pokemon-name"
              type="text"
              value={name}
              onChange={(event) => setName(event.target.value)}
              placeholder="Ex.: pikachu"
              autoComplete="off"
            />
            <button type="submit" disabled={isLoading}>
              {isLoading ? "Buscando..." : "Buscar"}
            </button>
          </div>

          <p className={`status status-${status.type}`}>{status.message}</p>
        </form>
      </section>

      <section className="results-grid">
        <article className="metric-card accent-yellow">
          <span className="metric-label">ID</span>
          <strong>{pokemon?.id ?? "--"}</strong>
        </article>
        <article className="metric-card accent-red">
          <span className="metric-label">Nome</span>
          <strong>{pokemon?.name || "--"}</strong>
        </article>
        <article className="metric-card accent-blue">
          <span className="metric-label">Tipos</span>
          <strong>{pokemon?.types?.join(" / ") || "--"}</strong>
        </article>
        <article className="metric-card accent-green">
          <span className="metric-label">Altura</span>
          <strong>{pokemon ? `${pokemon.heightMeters} m` : "--"}</strong>
        </article>
        <article className="metric-card accent-orange">
          <span className="metric-label">Peso</span>
          <strong>{pokemon ? `${pokemon.weightKilograms} kg` : "--"}</strong>
        </article>
        <article className="metric-card accent-navy">
          <span className="metric-label">Base Experience</span>
          <strong>{pokemon?.baseExperience ?? "--"}</strong>
        </article>
      </section>
    </main>
  );
}
