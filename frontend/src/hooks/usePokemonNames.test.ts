import { renderHook, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { jsonResponse, names } from "../test/fixtures";
import { NAMES_MAX_AGE_MS, NAMES_STORAGE_KEY, usePokemonNames } from "./usePokemonNames";

describe("usePokemonNames", () => {
  it("busca a lista na API e guarda no localStorage", async () => {
    const fetchMock = vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse(names));

    const { result } = renderHook(() => usePokemonNames());

    await waitFor(() => expect(result.current.names).toHaveLength(names.length));
    expect(fetchMock).toHaveBeenCalledTimes(1);
    expect(JSON.parse(localStorage.getItem(NAMES_STORAGE_KEY)!).names).toHaveLength(names.length);
  });

  it("usa a lista guardada quando ainda é recente", () => {
    localStorage.setItem(NAMES_STORAGE_KEY, JSON.stringify({ savedAt: Date.now(), names }));
    const fetchMock = vi.spyOn(globalThis, "fetch");

    const { result } = renderHook(() => usePokemonNames());

    expect(result.current.names).toHaveLength(names.length);
    expect(fetchMock).not.toHaveBeenCalled();
  });

  it("busca de novo quando a lista guardada expirou", async () => {
    localStorage.setItem(
      NAMES_STORAGE_KEY,
      JSON.stringify({ savedAt: Date.now() - NAMES_MAX_AGE_MS - 1, names: [] }),
    );
    const fetchMock = vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse(names));

    const { result } = renderHook(() => usePokemonNames());

    await waitFor(() => expect(result.current.names).toHaveLength(names.length));
    expect(fetchMock).toHaveBeenCalledTimes(1);
  });

  it("marca falha sem quebrar quando a API está fora", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse({ status: 502 }, 502));

    const { result } = renderHook(() => usePokemonNames());

    await waitFor(() => expect(result.current.failed).toBe(true));
    expect(result.current.names).toEqual([]);
  });
});
