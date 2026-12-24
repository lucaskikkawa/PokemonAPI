// Espelha os DTOs da API (PokemonAPI/Dtos).

export interface PokemonStat {
  name: string;
  baseValue: number;
}

export interface PokemonAbility {
  name: string;
  isHidden: boolean;
}

export interface PokemonCries {
  latest: string | null;
  legacy: string | null;
}

export interface Pokemon {
  id: number;
  name: string;
  baseExperience: number | null;
  heightMeters: number;
  weightKilograms: number;
  types: string[];
  stats: PokemonStat[];
  abilities: PokemonAbility[];
  artworkUrl: string | null;
  cries: PokemonCries;
}

export interface PokemonName {
  id: number;
  name: string;
}
