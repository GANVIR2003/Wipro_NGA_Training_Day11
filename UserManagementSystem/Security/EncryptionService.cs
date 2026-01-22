using System.Security.Cryptography;
using System.Text;

namespace UserManagementSystem.Security
{
    public static class EncryptionService
    {
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("1234567890123456");
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("6543210987654321");

        public static string Encrypt(string data)
        {
            using Aes aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            byte[] encrypted = aes.CreateEncryptor()
                .TransformFinalBlock(
                Encoding.UTF8.GetBytes(data), 0, data.Length);

            return Convert.ToBase64String(encrypted);
        }

        public static string Decrypt(string data)
        {
            using Aes aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            byte[] decrypted = aes.CreateDecryptor()
                .TransformFinalBlock(
                Convert.FromBase64String(data), 0,
                Convert.FromBase64String(data).Length);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
