using System.Globalization;
using System.Text;

namespace appPetCare.Services
{
    public static class CpfUtil
    {
        public static string SomenteDigitos(string? texto) =>
            new string((texto ?? string.Empty).Where(char.IsDigit).ToArray());

        public static bool Validar(string? cpf)
        {
            var c = SomenteDigitos(cpf);
            if (c.Length != 11 || c.Distinct().Count() == 1) return false;

            for (int i = 9; i <= 10; i++)
            {
                int soma = 0;
                for (int j = 0; j < i; j++) soma += (c[j] - '0') * (i + 1 - j);
                int digito = (soma * 10) % 11 % 10;
                if (c[i] - '0' != digito) return false;
            }
            return true;
        }

        public static string Formatar(string? cpf)
        {
            var c = SomenteDigitos(cpf);
            return c.Length == 11 ? $"{c[..3]}.{c[3..6]}.{c[6..9]}-{c[9..]}" : string.Empty;
        }

  
        public static string Mascarar(string? cpf)
        {
            var c = SomenteDigitos(cpf);
            return c.Length == 11 ? $"***.{c[3..6]}.{c[6..9]}-**" : "—";
        }
    }

    public static class TextoUtil
    {
        public static string Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            var decomposto = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in decomposto)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            return sb.ToString().ToLowerInvariant().Trim();
        }
    }
}