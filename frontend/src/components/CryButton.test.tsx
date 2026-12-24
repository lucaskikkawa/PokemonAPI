import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { pikachu } from "../test/fixtures";
import { CryButton } from "./CryButton";

const played: string[] = [];
let failingSources = new Set<string>();

class FakeAudio {
  onended: (() => void) | null = null;
  constructor(public src: string) {}
  play() {
    played.push(this.src);
    return failingSources.has(this.src)
      ? Promise.reject(new Error("NotSupportedError"))
      : Promise.resolve();
  }
  pause() {}
}

describe("CryButton", () => {
  beforeEach(() => {
    played.length = 0;
    failingSources = new Set();
    vi.stubGlobal("Audio", FakeAudio);
  });

  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it("toca o grito atual", async () => {
    render(<CryButton cries={pikachu.cries} pokemonName="Pikachu" />);

    await userEvent.click(screen.getByRole("button", { name: "Tocar o grito de Pikachu" }));

    expect(played).toEqual([pikachu.cries.latest]);
    expect(screen.getByText("Tocando...")).toBeInTheDocument();
  });

  it("cai para o grito antigo quando o atual não toca", async () => {
    failingSources = new Set([pikachu.cries.latest!]);
    render(<CryButton cries={pikachu.cries} pokemonName="Pikachu" />);

    await userEvent.click(screen.getByRole("button", { name: /tocar o grito/i }));

    expect(played).toEqual([pikachu.cries.latest, pikachu.cries.legacy]);
    expect(screen.getByText("Tocando...")).toBeInTheDocument();
  });

  it("avisa quando nenhum áudio toca", async () => {
    failingSources = new Set([pikachu.cries.latest!, pikachu.cries.legacy!]);
    render(<CryButton cries={pikachu.cries} pokemonName="Pikachu" />);

    await userEvent.click(screen.getByRole("button", { name: /tocar o grito/i }));

    expect(screen.getByRole("alert")).toHaveTextContent("não conseguiu tocar");
  });

  it("fica desabilitado quando o Pokémon não tem grito", () => {
    render(<CryButton cries={{ latest: null, legacy: null }} pokemonName="Pikachu" />);

    expect(screen.getByRole("button", { name: "Sem grito disponível" })).toBeDisabled();
  });
});
