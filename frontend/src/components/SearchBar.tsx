import { useId, useMemo, useState, type FormEvent, type KeyboardEvent } from "react";
import type { PokemonName } from "../api/types";
import { useDebouncedValue } from "../hooks/useDebouncedValue";
import { createNameSearcher, formatPokemonName } from "../lib/nameSearch";
import "./SearchBar.css";

export type SearchStatus = "idle" | "loading" | "success" | "error";

interface SearchBarProps {
  isLoading: boolean;
  status: SearchStatus;
  message: string;
  names: PokemonName[];
  onSearch: (nameOrId: string) => void;
}

export const SUGGESTION_DEBOUNCE_MS = 150;

/**
 * Campo de busca com sugestões, no padrão combobox do WAI-ARIA:
 * setas navegam, Enter escolhe, Esc fecha.
 */
export function SearchBar({ isLoading, status, message, names, onSearch }: SearchBarProps) {
  const [value, setValue] = useState("");
  const [isOpen, setIsOpen] = useState(false);
  const [activeIndex, setActiveIndex] = useState(-1);
  const listboxId = useId();
  const inputId = useId();

  const searcher = useMemo(() => createNameSearcher(names), [names]);
  const query = useDebouncedValue(value, SUGGESTION_DEBOUNCE_MS);
  const suggestions = useMemo(() => searcher.search(query), [searcher, query]);
  const showSuggestions = isOpen && suggestions.length > 0 && value.trim().length > 0;

  function optionId(index: number) {
    return `${listboxId}-option-${index}`;
  }

  function choose(name: string) {
    setValue(name);
    setIsOpen(false);
    setActiveIndex(-1);
    onSearch(name);
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const active = showSuggestions ? suggestions[activeIndex] : undefined;
    if (active) {
      choose(active.name);
      return;
    }
    setIsOpen(false);
    onSearch(value.trim());
  }

  function handleKeyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.key === "ArrowDown") {
      event.preventDefault();
      setIsOpen(true);
      setActiveIndex((index) => (suggestions.length === 0 ? -1 : (index + 1) % suggestions.length));
    } else if (event.key === "ArrowUp") {
      event.preventDefault();
      setIsOpen(true);
      setActiveIndex((index) =>
        suggestions.length === 0 ? -1 : (index - 1 + suggestions.length) % suggestions.length,
      );
    } else if (event.key === "Escape") {
      setIsOpen(false);
      setActiveIndex(-1);
    }
  }

  return (
    <form className="search-panel" onSubmit={handleSubmit} role="search">
      <label className="field-label" htmlFor={inputId}>
        Nome ou número do Pokémon
      </label>
      <div className="field-row">
        <div className="combobox">
          <input
            id={inputId}
            name="pokemon-name"
            type="text"
            role="combobox"
            aria-autocomplete="list"
            aria-expanded={showSuggestions}
            aria-controls={listboxId}
            aria-activedescendant={
              showSuggestions && activeIndex >= 0 ? optionId(activeIndex) : undefined
            }
            value={value}
            onChange={(event) => {
              setValue(event.target.value);
              setIsOpen(true);
              setActiveIndex(-1);
            }}
            onKeyDown={handleKeyDown}
            onBlur={() => setIsOpen(false)}
            onFocus={() => setIsOpen(true)}
            placeholder="Ex.: pikachu ou 25"
            autoComplete="off"
          />
          <ul
            id={listboxId}
            role="listbox"
            aria-label="Sugestões"
            className="suggestions"
            hidden={!showSuggestions}
          >
            {showSuggestions &&
              suggestions.map((suggestion, index) => (
                <li
                  key={suggestion.id}
                  id={optionId(index)}
                  role="option"
                  aria-selected={index === activeIndex}
                  className={index === activeIndex ? "suggestion is-active" : "suggestion"}
                  // mousedown evita que o blur do campo feche a lista antes do clique.
                  onMouseDown={(event) => event.preventDefault()}
                  onClick={() => choose(suggestion.name)}
                  onMouseEnter={() => setActiveIndex(index)}
                >
                  <span className="suggestion-number">#{suggestion.id}</span>
                  <span>{formatPokemonName(suggestion.name)}</span>
                </li>
              ))}
          </ul>
        </div>
        <button type="submit" disabled={isLoading}>
          {isLoading ? "Buscando..." : "Buscar"}
        </button>
      </div>

      <p className={`status status-${status}`} role="status" aria-live="polite">
        {message}
      </p>
    </form>
  );
}
