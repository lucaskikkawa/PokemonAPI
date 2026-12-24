import { describe, expect, it } from "vitest";
import { names } from "../test/fixtures";
import { createNameSearcher, formatPokemonName, normalizeQuery } from "./nameSearch";

describe("nameSearch", () => {
  const searcher = createNameSearcher(names);

  it("tolera erro de digitação: pikachi sugere pikachu", () => {
    expect(searcher.search("pikachi")[0]?.name).toBe("pikachu");
  });

  it("acha nomes com espaço e ponto", () => {
    expect(searcher.search("Mr. Mime")[0]?.name).toBe("mr-mime");
  });

  it("busca pelo número: exato primeiro, depois os que começam igual", () => {
    expect(searcher.search("25").map((n) => n.id)).toEqual([25, 250, 251]);
  });

  it("aceita número com zeros à esquerda", () => {
    expect(searcher.search("025")[0]?.name).toBe("pikachu");
  });

  it("não sugere nada para texto vazio", () => {
    expect(searcher.search("   ")).toEqual([]);
  });

  it("respeita o limite", () => {
    expect(searcher.search("2", 2)).toHaveLength(2);
  });

  it("normaliza e formata nomes", () => {
    expect(normalizeQuery("  Flabébé ")).toBe("flabebe");
    expect(formatPokemonName("mr-mime")).toBe("Mr-Mime");
  });
});
