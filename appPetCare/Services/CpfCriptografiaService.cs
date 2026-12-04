using System.Security.Cryptography;
using System.Text;

namespace appPetCare.Services
{
    public class CpfCriptografiaService
    {
        private const int TamanhoNonce = 12;
        private const int TamanhoTag = 16;
        private readonly byte[] _chave;

        public CpfCriptografiaService(IConfiguration configuration)
        {
            var base64 = configuration["Seguranca:ChaveCpf"]
                ?? throw new InvalidOperationException("Configure Seguranca:ChaveCpf no appsettings.json.");
            _chave = Convert.FromBase64String(base64);
            if (_chave.Length != 32)
                throw new InvalidOperationException("A chave deve ter 32 bytes (AES-256) em Base64.");
        }

        public string Criptografar(string cpf)
        {
            var texto = Encoding.UTF8.GetBytes(CpfUtil.SomenteDigitos(cpf));
            var nonce = RandomNumberGenerator.GetBytes(TamanhoNonce);
            var cifrado = new byte[texto.Length];
            var tag = new byte[TamanhoTag];

            using var aes = new AesGcm(_chave, TamanhoTag);
            aes.Encrypt(nonce, texto, cifrado, tag);

            var resultado = new byte[TamanhoNonce + TamanhoTag + cifrado.Length];
            Buffer.BlockCopy(nonce, 0, resultado, 0, TamanhoNonce);
            Buffer.BlockCopy(tag, 0, resultado, TamanhoNonce, TamanhoTag);
            Buffer.BlockCopy(cifrado, 0, resultado, TamanhoNonce + TamanhoTag, cifrado.Length);
            return Convert.ToBase64String(resultado);
        }

        public string Descriptografar(string? valorCriptografado)
        {
            if (string.IsNullOrWhiteSpace(valorCriptografado)) return string.Empty;
            try
            {
                var dados = Convert.FromBase64String(valorCriptografado);
                var nonce = dados.AsSpan(0, TamanhoNonce);
                var tag = dados.AsSpan(TamanhoNonce, TamanhoTag);
                var cifrado = dados.AsSpan(TamanhoNonce + TamanhoTag);
                var texto = new byte[cifrado.Length];

                using var aes = new AesGcm(_chave, TamanhoTag);
                aes.Decrypt(nonce, cifrado, tag, texto);
                return Encoding.UTF8.GetString(texto);
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException or ArgumentException)
            {
                return string.Empty;
            }
        }
    }
}