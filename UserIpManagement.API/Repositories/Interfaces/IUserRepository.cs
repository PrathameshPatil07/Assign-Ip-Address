using UserIpManagement.API.Models;

namespace UserIpManagement.API.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<int> CreateUserAsync(User user,List<string> allowedIps);
        Task<bool> UpdateUserAsync(User user, List<string> allowedIps);

        Task<bool> DeleteUserASync(int userId);
        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(int userId);

        Task<(bool UserExistsAsync,bool EmailExistAsync)> CheckUniqueUsernameEmailAsync(int? userId,string Username,string Email);
    }
}
