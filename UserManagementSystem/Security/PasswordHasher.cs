using System.Security.Cryptography;
using System.Text;

namespace UserManagementSystem.Security
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(
                Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashBytes);
        }
    }
}

