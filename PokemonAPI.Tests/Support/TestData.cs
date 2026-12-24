namespace PokemonAPI.Tests.Support;

/// <summary>Lê os JSON gravados em Fixtures/.</summary>
public static class TestData
{
    public static string Read(string fileName) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fileName));
}
