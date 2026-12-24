import { describe, expect, it, vi } from "vitest";
import { jsonResponse, pikachu } from "../test/fixtures";
import { ApiError, getPokemon, getPokemonNames } from "./pokemonApi";

describe("pokemonApi", () => {
  it("busca o Pokémon pela rota REST, com o nome codificado", async () => {
    const fetchMock = vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse(pikachu));

    const result = await getPokemon("mr mime");

    expect(fetchMock).toHaveBeenCalledWith("/api/pokemon/mr%20mime", expect.anything());
    expect(result).toEqual(pikachu);
  });

  it("usa o detail do ProblemDetails como mensagem de erro", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(
      jsonResponse({ status: 404, title: "Pokémon não encontrado", detail: "Não existe." }, 404),
    );

    const error = await getPokemon("missingno").catch((e: unknown) => e);

    expect(error).toBeInstanceOf(ApiError);
    expect((error as ApiError).status).toBe(404);
    expect((error as ApiError).message).toBe("Não existe.");
  });

  it("usa uma mensagem padrão quando o erro não tem JSON", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(new Response("falhou", { status: 502 }));

    await expect(getPokemon("pikachu")).rejects.toThrow("Ocorreu um erro ao falar com a API.");
  });

  it("busca a lista de nomes", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse([{ id: 25, name: "pikachu" }]));

    await expect(getPokemonNames()).resolves.toEqual([{ id: 25, name: "pikachu" }]);
  });
});
