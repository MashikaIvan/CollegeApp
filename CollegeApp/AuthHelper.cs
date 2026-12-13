using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CollegeApp
{
    public static class AuthHelper
    {
        public static string ComputeHash(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.Unicode.GetBytes(password + salt);
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToUpper();
            }
        }

        public static rUsers Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
                return null;

            var user = App.Context.rUsers.AsNoTracking()
                .FirstOrDefault(u => u.Login == login);

            if (user == null) return null;

            var hash = ComputeHash(password, user.PasswordSalt);
            return string.Equals(hash, user.PasswordHash, StringComparison.OrdinalIgnoreCase)
                ? user
                : null;
        }
    }
}
