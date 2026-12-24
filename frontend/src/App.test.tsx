import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it } from "vitest";
import App from "./App";
import { jsonResponse, mockApi } from "./test/fixtures";

describe("App", () => {
  it("mostra o Pokémon encontrado", async () => {
    mockApi();
    render(<App />);

    await userEvent.type(screen.getByRole("combobox"), "pikachu");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(await screen.findByText("#0025")).toBeInTheDocument();
    expect(screen.getByRole("status")).toHaveTextContent("Pokémon encontrado.");
  });

  it("busca pela sugestão escolhida", async () => {
    const fetchMock = mockApi();
    render(<App />);

    await userEvent.type(screen.getByRole("combobox"), "pikachi");
    await userEvent.click(await screen.findByRole("option", { name: /pikachu/i }));

    expect(await screen.findByText("#0025")).toBeInTheDocument();
    expect(fetchMock).toHaveBeenCalledWith("/api/pokemon/pikachu", expect.anything());
  });

  it("mostra a mensagem de erro da API", async () => {
    mockApi(() => jsonResponse({ status: 404, detail: "Não existe Pokémon com esse nome." }, 404));
    render(<App />);

    await userEvent.type(screen.getByRole("combobox"), "missingno");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(await screen.findByText("Não existe Pokémon com esse nome.")).toBeInTheDocument();
  });

  it("pede um nome quando a busca está vazia", async () => {
    const fetchMock = mockApi();
    render(<App />);

    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(screen.getByRole("status")).toHaveTextContent("Informe o nome ou o número");
    const pokemonCalls = fetchMock.mock.calls.filter(([url]) => !String(url).endsWith("/names"));
    expect(pokemonCalls).toHaveLength(0);
  });
});
