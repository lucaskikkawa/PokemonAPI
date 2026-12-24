import { useState, type FormEvent } from "react";
import "./SearchBar.css";

export type SearchStatus = "idle" | "loading" | "success" | "error";

interface SearchBarProps {
  isLoading: boolean;
  status: SearchStatus;
  message: string;
  onSearch: (nameOrId: string) => void;
}

export function SearchBar({ isLoading, status, message, onSearch }: SearchBarProps) {
  const [value, setValue] = useState("");

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    onSearch(value.trim());
  }

  return (
    <form className="search-panel" onSubmit={handleSubmit}>
      <label className="field-label" htmlFor="pokemon-name">
        Nome ou número do Pokémon
      </label>
      <div className="field-row">
        <input
          id="pokemon-name"
          name="pokemon-name"
          type="text"
          value={value}
          onChange={(event) => setValue(event.target.value)}
          placeholder="Ex.: pikachu ou 25"
          autoComplete="off"
        />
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
