using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SistemaGestionEscolar.Helpers
{
    public static class PasswordHelper
    {
        public static bool ValidatePasswordComplexity(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return false;

            // Al menos una letra minúscula
            if (!Regex.IsMatch(password, @"[a-z]"))
                return false;

            // Al menos un número
            if (!Regex.IsMatch(password, @"\d"))
                return false;

            return true;
        }

        public static string GenerateRandomPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var random = new Random();

            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
