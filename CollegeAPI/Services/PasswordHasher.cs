using System.Security.Cryptography;
using System.Text;

namespace CollegeAPI.Services
{
    public static class PasswordHasher
    {
        public static string ComputeHash(string password, string salt)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.Unicode.GetBytes(password + salt); 
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }

        public static bool Verify(string password, string salt, string expectedHash)
            => string.Equals(ComputeHash(password, salt), expectedHash,
                             StringComparison.OrdinalIgnoreCase);
    }
}