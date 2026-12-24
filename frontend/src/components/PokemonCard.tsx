import type { Pokemon } from "../api/types";
import "./PokemonCard.css";

interface PokemonCardProps {
  pokemon: Pokemon | null;
}

const numberFormat = new Intl.NumberFormat("pt-BR", { maximumFractionDigits: 1 });

export function PokemonCard({ pokemon }: PokemonCardProps) {
  return (
    <section className="results-grid" aria-label="Dados do Pokémon">
      <article className="metric-card accent-yellow">
        <span className="metric-label">Número</span>
        <strong>{pokemon ? `#${pokemon.id}` : "--"}</strong>
      </article>
      <article className="metric-card accent-red">
        <span className="metric-label">Nome</span>
        <strong>{pokemon?.name ?? "--"}</strong>
      </article>
      <article className="metric-card accent-blue">
        <span className="metric-label">Tipos</span>
        <strong>{pokemon?.types.join(" / ") || "--"}</strong>
      </article>
      <article className="metric-card accent-green">
        <span className="metric-label">Altura</span>
        <strong>{pokemon ? `${numberFormat.format(pokemon.heightMeters)} m` : "--"}</strong>
      </article>
      <article className="metric-card accent-orange">
        <span className="metric-label">Peso</span>
        <strong>{pokemon ? `${numberFormat.format(pokemon.weightKilograms)} kg` : "--"}</strong>
      </article>
      <article className="metric-card accent-navy">
        <span className="metric-label">Experiência base</span>
        <strong>{pokemon?.baseExperience ?? "--"}</strong>
      </article>
    </section>
  );
}
