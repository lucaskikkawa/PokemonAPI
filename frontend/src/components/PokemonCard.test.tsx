import { render, screen, within } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { pikachu } from "../test/fixtures";
import { PokemonCard } from "./PokemonCard";

describe("PokemonCard", () => {
  it("mostra um espaço vazio quando não há Pokémon", () => {
    render(<PokemonCard pokemon={null} isLoading={false} />);

    expect(screen.getByText("Os dados do Pokémon aparecem aqui.")).toBeInTheDocument();
  });

  it("mostra o esqueleto enquanto carrega", () => {
    render(<PokemonCard pokemon={null} isLoading />);

    expect(screen.getByLabelText("Carregando Pokémon")).toHaveAttribute("aria-busy", "true");
  });

  it("mostra arte, número, nome, tipos e medidas", () => {
    render(<PokemonCard pokemon={pikachu} isLoading={false} />);

    expect(screen.getByRole("img", { name: "Arte oficial de Pikachu" })).toHaveAttribute(
      "src",
      pikachu.artworkUrl,
    );
    expect(screen.getByText("#0025")).toBeInTheDocument();
    expect(screen.getByRole("heading", { name: "Pikachu" })).toBeInTheDocument();
    expect(within(screen.getByRole("list", { name: "Tipos" })).getByText("Elétrico")).toBeVisible();
    expect(screen.getByText("0,4 m")).toBeInTheDocument();
    expect(screen.getByText("6 kg")).toBeInTheDocument();
  });

  it("marca a habilidade oculta", () => {
    render(<PokemonCard pokemon={pikachu} isLoading={false} />);

    const hidden = screen.getByText("Lightning Rod").closest("li")!;
    expect(within(hidden).getByText("oculta")).toBeInTheDocument();
  });

  it("mostra os status base como barras com o valor", () => {
    render(<PokemonCard pokemon={pikachu} isLoading={false} />);

    const speed = screen.getByRole("meter", { name: "Velocidade" });
    expect(speed).toHaveAttribute("aria-valuenow", "90");
    expect(screen.getByText("total 125")).toBeInTheDocument();
  });

  it("avisa quando não há imagem", () => {
    render(<PokemonCard pokemon={{ ...pikachu, artworkUrl: null }} isLoading={false} />);

    expect(screen.getByText("Sem imagem")).toBeInTheDocument();
  });
});
