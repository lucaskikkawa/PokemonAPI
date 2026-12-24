import { useEffect, useState } from "react";
import { getPokemonNames } from "../api/pokemonApi";
import type { PokemonName } from "../api/types";

export const NAMES_STORAGE_KEY = "pokemonapi:names:v1";
export const NAMES_MAX_AGE_MS = 7 * 24 * 60 * 60 * 1000;

interface StoredNames {
  savedAt: number;
  names: PokemonName[];
}

function readStoredNames(now: number): PokemonName[] | null {
  try {
    const raw = localStorage.getItem(NAMES_STORAGE_KEY);
    if (!raw) {
      return null;
    }
    const stored = JSON.parse(raw) as StoredNames;
    if (!Array.isArray(stored.names) || now - stored.savedAt > NAMES_MAX_AGE_MS) {
      return null;
    }
    return stored.names;
  } catch {
    return null;
  }
}

function storeNames(names: PokemonName[]) {
  try {
    const value: StoredNames = { savedAt: Date.now(), names };
    localStorage.setItem(NAMES_STORAGE_KEY, JSON.stringify(value));
  } catch {
    // localStorage cheio ou bloqueado: segue sem guardar
  }
}

/**
 * Carrega a lista de nomes uma vez. Guarda no localStorage por 7 dias,
 * porque a lista quase nunca muda.
 */
export function usePokemonNames() {
  const [names, setNames] = useState<PokemonName[]>(() => readStoredNames(Date.now()) ?? []);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    if (names.length > 0) {
      return;
    }

    const controller = new AbortController();

    getPokemonNames(controller.signal)
      .then((loaded) => {
        if (!Array.isArray(loaded)) {
          throw new Error("Lista de nomes inválida.");
        }
        storeNames(loaded);
        setNames(loaded);
      })
      .catch(() => {
        if (!controller.signal.aborted) {
          setFailed(true);
        }
      });

    return () => controller.abort();
    // Carrega só na montagem; depois a lista fica em memória.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  return { names, failed };
}
