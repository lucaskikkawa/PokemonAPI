using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PokemonAPI.Services
{
    /// <summary>
    /// Converte o que a pessoa digitou no formato de nome da PokéAPI.
    /// Ex.: "Mr. Mime" vira "mr-mime", "Nidoran♀" vira "nidoran-f", "Flabébé" vira "flabebe" e "025" vira "25".
    /// </summary>
    public static partial class PokemonNameNormalizer
    {
        public static string Normalize(string input)
        {
            string text = input.Trim().ToLowerInvariant()
                .Replace("♀", "-f")
                .Replace("♂", "-m")
                .Replace("'", string.Empty)
                .Replace("’", string.Empty);

            text = RemoveDiacritics(text);
            text = Separators().Replace(text, "-");
            text = RepeatedHyphens().Replace(text, "-").Trim('-');

            if (text.Length > 0 && text.All(char.IsAsciiDigit))
            {
                text = text.TrimStart('0');
                if (text.Length == 0)
                {
                    text = "0";
                }
            }

            return text;
        }

        private static string RemoveDiacritics(string text)
        {
            string decomposed = text.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);

            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        [GeneratedRegex(@"[\s._:]+")]
        private static partial Regex Separators();

        [GeneratedRegex("-{2,}")]
        private static partial Regex RepeatedHyphens();
    }
}
