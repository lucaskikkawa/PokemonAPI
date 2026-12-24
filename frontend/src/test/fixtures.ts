import { vi } from "vitest";
import type { Pokemon } from "../api/types";

export const pikachu: Pokemon = {
  id: 25,
  name: "pikachu",
  baseExperience: 112,
  heightMeters: 0.4,
  weightKilograms: 6,
  types: ["electric"],
  stats: [
    { name: "hp", baseValue: 35 },
    { name: "speed", baseValue: 90 },
  ],
  abilities: [
    { name: "static", isHidden: false },
    { name: "lightning-rod", isHidden: true },
  ],
  artworkUrl:
    "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/25.png",
  cries: {
    latest: "https://raw.githubusercontent.com/PokeAPI/cries/main/cries/pokemon/latest/25.ogg",
    legacy: "https://raw.githubusercontent.com/PokeAPI/cries/main/cries/pokemon/legacy/25.ogg",
  },
};

export function jsonResponse(body: unknown, status = 200): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "Content-Type": status >= 400 ? "application/problem+json" : "application/json" },
  });
}

export const names = [
  { id: 1, name: "bulbasaur" },
  { id: 25, name: "pikachu" },
  { id: 26, name: "raichu" },
  { id: 122, name: "mr-mime" },
  { id: 250, name: "ho-oh" },
  { id: 251, name: "celebi" },
];

/** Mock de fetch que responde por rota: lista de nomes e Pokémon. */
export function mockApi(pokemonResponse: () => Response = () => jsonResponse(pikachu)) {
  return vi.spyOn(globalThis, "fetch").mockImplementation(async (input) => {
    const url = String(input);
    if (url.endsWith("/api/pokemon/names")) {
      return jsonResponse(names);
    }
    return pokemonResponse();
  });
}
