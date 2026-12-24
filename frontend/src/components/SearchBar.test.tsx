import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";
import { SearchBar } from "./SearchBar";

describe("SearchBar", () => {
  it("envia o texto digitado, sem espaços nas pontas", async () => {
    const onSearch = vi.fn();
    render(<SearchBar isLoading={false} status="idle" message="" onSearch={onSearch} />);

    await userEvent.type(screen.getByLabelText(/nome ou número/i), "  pikachu  ");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(onSearch).toHaveBeenCalledWith("pikachu");
  });

  it("desabilita o botão enquanto carrega", () => {
    render(<SearchBar isLoading status="loading" message="Buscando..." onSearch={vi.fn()} />);

    expect(screen.getByRole("button", { name: "Buscando..." })).toBeDisabled();
  });
});
