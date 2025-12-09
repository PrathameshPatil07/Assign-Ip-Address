using UserIpManagement.API.Models;
using UserIpManagement.API.DTOs;

namespace UserIpManagement.API.Services.Interfaces
{
    public interface IPasswordService
    {
        string GenerateSalt();
        string HashPassword(string password, string salt);

        bool VerifyPassword(string password, string salt, string storedHash);
    }
}
