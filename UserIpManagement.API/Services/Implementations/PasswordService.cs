using System.Security.Cryptography;
using UserIpManagement.API.Services.Interfaces;

namespace UserIpManagement.API.Services.Implementations
{
    public class PasswordService : IPasswordService
    {
        public string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            RandomNumberGenerator.Fill(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }

        public string HashPassword(string password, string salt)
        { 
            var saltBytes = Convert.FromBase64String(salt);
            var hashed = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256).GetBytes(32);

            return Convert.ToBase64String(hashed);
        }

        public bool VerifyPassword(string password, string salt, string storedHash)
        {
            return HashPassword(password, salt) == storedHash;
        }
    }
}
