using System;
using System.Security.Cryptography;
using System.Text;

namespace KooliProjekt.Application.Infrastructure.Security
{
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool Verify(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
            {
                return false;
            }

            return Hash(password) == hashedPassword;
        }
    }
}
