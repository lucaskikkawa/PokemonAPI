import type { Pokemon } from "../api/types";
import { formatPokemonName } from "../lib/nameSearch";
import {
  formatAbilityName,
  formatDexNumber,
  MAX_BASE_STAT,
  statLabel,
  typeLabel,
} from "../lib/pokemonText";
import { CryButton } from "./CryButton";
import "./PokemonCard.css";

interface PokemonCardProps {
  pokemon: Pokemon | null;
  isLoading: boolean;
}

const numberFormat = new Intl.NumberFormat("pt-BR", { maximumFractionDigits: 1 });

export function PokemonCard({ pokemon, isLoading }: PokemonCardProps) {
  if (isLoading) {
    return <CardSkeleton />;
  }

  if (!pokemon) {
    return (
      <section className="pokemon-empty" aria-label="Dados do Pokémon">
        <p>Os dados do Pokémon aparecem aqui.</p>
      </section>
    );
  }

  const mainType = pokemon.types[0] ?? "normal";
  const total = pokemon.stats.reduce((sum, stat) => sum + stat.baseValue, 0);
  const displayName = formatPokemonName(pokemon.name);

  return (
    <article className={`pokemon-card type-bg-${mainType}`} aria-label={`Dados de ${displayName}`}>
      <div className="pokemon-art">
        {pokemon.artworkUrl ? (
          <img src={pokemon.artworkUrl} alt={`Arte oficial de ${displayName}`} loading="lazy" />
        ) : (
          <div className="pokemon-art-missing">Sem imagem</div>
        )}
      </div>

      <div className="pokemon-info">
        <header className="pokemon-header">
          <span className="pokemon-number">{formatDexNumber(pokemon.id)}</span>
          <h2>{displayName}</h2>
          <ul className="type-list" aria-label="Tipos">
            {pokemon.types.map((type) => (
              <li key={type} className={`type-badge type-${type}`}>
                {typeLabel(type)}
              </li>
            ))}
          </ul>
          <CryButton cries={pokemon.cries} pokemonName={displayName} />
        </header>

        <dl className="metric-row">
          <div className="metric-card accent-green">
            <dt className="metric-label">Altura</dt>
            <dd>{numberFormat.format(pokemon.heightMeters)} m</dd>
          </div>
          <div className="metric-card accent-orange">
            <dt className="metric-label">Peso</dt>
            <dd>{numberFormat.format(pokemon.weightKilograms)} kg</dd>
          </div>
          <div className="metric-card accent-navy">
            <dt className="metric-label">Exp. base</dt>
            <dd>{pokemon.baseExperience ?? "--"}</dd>
          </div>
        </dl>

        <section className="pokemon-section" aria-label="Habilidades">
          <h3>Habilidades</h3>
          <ul className="ability-list">
            {pokemon.abilities.map((ability) => (
              <li key={ability.name}>
                {formatAbilityName(ability.name)}
                {ability.isHidden && <span className="ability-hidden">oculta</span>}
              </li>
            ))}
          </ul>
        </section>

        <section className="pokemon-section" aria-label="Status base">
          <h3>
            Status base <span className="stat-total">total {total}</span>
          </h3>
          <ul className="stat-list">
            {pokemon.stats.map((stat) => (
              <li key={stat.name} className="stat-row">
                <span className="stat-name">{statLabel(stat.name)}</span>
                <span className="stat-value">{stat.baseValue}</span>
                <span
                  className="stat-bar"
                  role="meter"
                  aria-label={statLabel(stat.name)}
                  aria-valuemin={0}
                  aria-valuemax={MAX_BASE_STAT}
                  aria-valuenow={stat.baseValue}
                >
                  <span
                    className="stat-bar-fill"
                    style={{ width: `${Math.min(100, (stat.baseValue / MAX_BASE_STAT) * 100)}%` }}
                  />
                </span>
              </li>
            ))}
          </ul>
        </section>
      </div>
    </article>
  );
}

function CardSkeleton() {
  return (
    <div className="pokemon-card is-skeleton" aria-busy="true" aria-label="Carregando Pokémon">
      <div className="pokemon-art skeleton-block" />
      <div className="pokemon-info">
        <div className="skeleton-line short" />
        <div className="skeleton-line" />
        <div className="skeleton-line" />
        <div className="skeleton-line" />
      </div>
    </div>
  );
}
