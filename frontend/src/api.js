export async function getPokemon(nameOrId) {
  const response = await fetch(`/api/pokemon/${encodeURIComponent(nameOrId)}`);

  if (!response.ok) {
    let message = "Ocorreu um erro ao buscar o pokemon.";
    try {
      const problem = await response.json();
      message = problem.detail || problem.title || message;
    } catch {
      // resposta sem JSON: mantém a mensagem padrão
    }
    throw new Error(message);
  }

  return response.json();
}
