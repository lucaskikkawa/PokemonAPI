const statLabels: Record<string, string> = {
  hp: "HP",
  attack: "Ataque",
  defense: "Defesa",
  "special-attack": "Atq. Esp.",
  "special-defense": "Def. Esp.",
  speed: "Velocidade",
};

const typeLabels: Record<string, string> = {
  normal: "Normal",
  fire: "Fogo",
  water: "Água",
  electric: "Elétrico",
  grass: "Planta",
  ice: "Gelo",
  fighting: "Lutador",
  poison: "Venenoso",
  ground: "Terrestre",
  flying: "Voador",
  psychic: "Psíquico",
  bug: "Inseto",
  rock: "Pedra",
  ghost: "Fantasma",
  dragon: "Dragão",
  dark: "Sombrio",
  steel: "Aço",
  fairy: "Fada",
};

/** O maior status base de toda a série (Blissey, HP 255); serve de escala para as barras. */
export const MAX_BASE_STAT = 255;

export function statLabel(name: string): string {
  return statLabels[name] ?? name;
}

export function typeLabel(name: string): string {
  return typeLabels[name] ?? name;
}

/** 25 -> "#0025" */
export function formatDexNumber(id: number): string {
  return `#${String(id).padStart(4, "0")}`;
}

/** "lightning-rod" -> "Lightning Rod" */
export function formatAbilityName(name: string): string {
  return name
    .split("-")
    .map((part) => (part ? part[0]!.toUpperCase() + part.slice(1) : part))
    .join(" ");
}
