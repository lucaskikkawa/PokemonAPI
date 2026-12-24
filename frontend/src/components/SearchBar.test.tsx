import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";
import { names } from "../test/fixtures";
import { SearchBar } from "./SearchBar";

function renderSearchBar(onSearch = vi.fn()) {
  render(
    <SearchBar isLoading={false} status="idle" message="" names={names} onSearch={onSearch} />,
  );
  return { onSearch, input: screen.getByRole("combobox") };
}

describe("SearchBar", () => {
  it("envia o texto digitado, sem espaços nas pontas", async () => {
    const { onSearch, input } = renderSearchBar();

    await userEvent.type(input, "  pikachu  ");
    await userEvent.click(screen.getByRole("button", { name: "Buscar" }));

    expect(onSearch).toHaveBeenCalledWith("pikachu");
  });

  it("desabilita o botão enquanto carrega", () => {
    render(
      <SearchBar isLoading status="loading" message="Buscando..." names={[]} onSearch={vi.fn()} />,
    );

    expect(screen.getByRole("button", { name: "Buscando..." })).toBeDisabled();
  });

  it("sugere Pikachu quando digita pikachi", async () => {
    const { input } = renderSearchBar();

    await userEvent.type(input, "pikachi");

    expect(await screen.findByRole("option", { name: /pikachu/i })).toBeInTheDocument();
    expect(input).toHaveAttribute("aria-expanded", "true");
  });

  it("escolhe a sugestão com setas e Enter", async () => {
    const { onSearch, input } = renderSearchBar();

    await userEvent.type(input, "mr mime");
    await screen.findByRole("option", { name: /mr-mime/i });
    await userEvent.keyboard("{ArrowDown}");

    const option = screen.getByRole("option", { name: /mr-mime/i });
    expect(option).toHaveAttribute("aria-selected", "true");
    expect(input).toHaveAttribute("aria-activedescendant", option.id);

    await userEvent.keyboard("{Enter}");

    expect(onSearch).toHaveBeenCalledWith("mr-mime");
    expect(input).toHaveValue("mr-mime");
    expect(screen.queryByRole("option")).not.toBeInTheDocument();
  });

  it("escolhe a sugestão com o mouse", async () => {
    const { onSearch, input } = renderSearchBar();

    await userEvent.type(input, "25");
    await userEvent.click(await screen.findByRole("option", { name: /pikachu/i }));

    expect(onSearch).toHaveBeenCalledWith("pikachu");
  });

  it("fecha as sugestões com Esc", async () => {
    const { input } = renderSearchBar();

    await userEvent.type(input, "pikachu");
    await screen.findByRole("option", { name: /pikachu/i });
    await userEvent.keyboard("{Escape}");

    expect(screen.queryByRole("option")).not.toBeInTheDocument();
    expect(input).toHaveAttribute("aria-expanded", "false");
  });
});
