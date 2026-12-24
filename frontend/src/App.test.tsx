import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";
import App from "./App";
import { jsonResponse, pikachu } from "./test/fixtures";

describe("App", () => {
  it("mostra o Pokémon encontrado", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(jsonResponse(pikachu));
    render(<App />);

    await userEvent.type(screen.getByLabelText(/nome ou número/i), "pikachu");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(await screen.findByText("#25")).toBeInTheDocument();
    expect(screen.getByRole("status")).toHaveTextContent("Pokémon encontrado.");
  });

  it("mostra a mensagem de erro da API", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(
      jsonResponse({ status: 404, detail: "Não existe Pokémon com esse nome." }, 404),
    );
    render(<App />);

    await userEvent.type(screen.getByLabelText(/nome ou número/i), "missingno");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(await screen.findByText("Não existe Pokémon com esse nome.")).toBeInTheDocument();
  });

  it("pede um nome quando a busca está vazia", async () => {
    const fetchMock = vi.spyOn(globalThis, "fetch");
    render(<App />);

    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(screen.getByRole("status")).toHaveTextContent("Informe o nome ou o número");
    expect(fetchMock).not.toHaveBeenCalled();
  });
});
