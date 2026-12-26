using System.Security.Cryptography;

namespace MadenImparatorlugu
{
    public class PasswordHelper
    {
        public static string CreateSalt()
        {
            return Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(16));
        }

        public static string HashPassword(string password, string salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                Convert.FromBase64String(salt),
                600000,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(hash);
        }
    }
}