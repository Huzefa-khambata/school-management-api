using System.Security.Cryptography;
using System.Text;

namespace HSMS.API.Database
{
    /// <summary>
    /// Keeps a reversible (AES-GCM) copy of a password so an Admin can view it.
    /// Login still checks the BCrypt hash. The key comes from "PasswordViewKey" in appsettings.json.
    /// </summary>
    public static class PasswordVault
    {
        private static byte[] _key = Array.Empty<byte>();

        public static void Configure(string secret) =>
            _key = SHA256.HashData(Encoding.UTF8.GetBytes(secret));

        public static string Encrypt(string text)
        {
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] plain = Encoding.UTF8.GetBytes(text);
            byte[] cipher = new byte[plain.Length];
            byte[] tag = new byte[16];

            using var aes = new AesGcm(_key, 16);
            aes.Encrypt(nonce, plain, cipher, tag);

            return Convert.ToBase64String(nonce.Concat(tag).Concat(cipher).ToArray());
        }

        public static string Decrypt(string value)
        {
            byte[] data = Convert.FromBase64String(value);
            byte[] plain = new byte[data.Length - 28];

            using var aes = new AesGcm(_key, 16);
            aes.Decrypt(data.AsSpan(0, 12), data.AsSpan(28), data.AsSpan(12, 16), plain);

            return Encoding.UTF8.GetString(plain);
        }
    }
}
