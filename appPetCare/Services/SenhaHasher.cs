using System.Security.Cryptography;

namespace appPetCare.Services
{
    public static class SenhaHasher
    {
        public static bool Verificar(string senha, string hashArmazenado)
        {
            try
            {
                var partes = hashArmazenado.Split('.');
                if (partes.Length != 3 || !int.TryParse(partes[0], out var iteracoes)) return false;

                var salt = Convert.FromBase64String(partes[1]);
                var esperado = Convert.FromBase64String(partes[2]);
                var calculado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}