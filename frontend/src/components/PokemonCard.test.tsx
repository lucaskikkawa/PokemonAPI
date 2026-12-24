import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { pikachu } from "../test/fixtures";
import { PokemonCard } from "./PokemonCard";

describe("PokemonCard", () => {
  it("mostra traços quando não há Pokémon", () => {
    render(<PokemonCard pokemon={null} />);

    expect(screen.getAllByText("--")).toHaveLength(6);
  });

  it("mostra os dados do Pokémon com unidades", () => {
    render(<PokemonCard pokemon={pikachu} />);

    expect(screen.getByText("#25")).toBeInTheDocument();
    expect(screen.getByText("pikachu")).toBeInTheDocument();
    expect(screen.getByText("electric")).toBeInTheDocument();
    expect(screen.getByText("0,4 m")).toBeInTheDocument();
    expect(screen.getByText("6 kg")).toBeInTheDocument();
  });
});
