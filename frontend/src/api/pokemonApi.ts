import type { Pokemon, PokemonName } from "./types";

// Vazio em desenvolvimento: o proxy do Vite repassa /api para a API.
const API_BASE_URL = (import.meta.env.VITE_API_URL ?? "").replace(/\/$/, "");

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

interface ProblemDetails {
  title?: string;
  detail?: string;
}

async function request<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, { signal });

  if (!response.ok) {
    let message = "Ocorreu um erro ao falar com a API.";
    try {
      const problem = (await response.json()) as ProblemDetails;
      message = problem.detail ?? problem.title ?? message;
    } catch {
      // resposta sem JSON: mantém a mensagem padrão
    }
    throw new ApiError(message, response.status);
  }

  return (await response.json()) as T;
}

export function getPokemon(nameOrId: string, signal?: AbortSignal): Promise<Pokemon> {
  return request<Pokemon>(`/api/pokemon/${encodeURIComponent(nameOrId)}`, signal);
}

export function getPokemonNames(signal?: AbortSignal): Promise<PokemonName[]> {
  return request<PokemonName[]>("/api/pokemon/names", signal);
}
