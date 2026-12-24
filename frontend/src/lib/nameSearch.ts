import Fuse from "fuse.js";
import type { PokemonName } from "../api/types";

export interface NameSearcher {
  search: (query: string, limit?: number) => PokemonName[];
}

/** Deixa o texto no formato dos nomes da PokéAPI ("Mr. Mime" -> "mr-mime"). */
export function normalizeQuery(query: string): string {
  return query
    .trim()
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/['’]/g, "")
    .replace(/[\s._:]+/g, "-")
    .replace(/-{2,}/g, "-");
}

/** "mr-mime" -> "Mr-Mime" */
export function formatPokemonName(name: string): string {
  return name
    .split("-")
    .map((part) => (part ? part[0]!.toUpperCase() + part.slice(1) : part))
    .join("-");
}

export function createNameSearcher(names: PokemonName[]): NameSearcher {
  const fuse = new Fuse(names, {
    keys: ["name"],
    threshold: 0.35,
    ignoreLocation: true,
  });

  return {
    search(query, limit = 8) {
      const normalized = normalizeQuery(query);
      if (!normalized) {
        return [];
      }

      // Só dígitos: busca pelo número da Pokédex (exato primeiro, depois os que começam igual).
      if (/^\d+$/.test(normalized)) {
        const id = Number(normalized);
        const exact = names.filter((n) => n.id === id);
        const prefix = names.filter((n) => n.id !== id && String(n.id).startsWith(String(id)));
        return [...exact, ...prefix].slice(0, limit);
      }

      return fuse.search(normalized, { limit }).map((result) => result.item);
    },
  };
}
