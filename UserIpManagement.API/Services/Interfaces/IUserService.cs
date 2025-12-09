using UserIpManagement.API.DTOs;
using UserIpManagement.API.Models;

namespace UserIpManagement.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserListDTO> CreateUserAsync(UserCreateDTO userCreateDTO);

        Task<UserListDTO> UpdateUserAsync(UserUpdateDTO userUpdateDTO);

        Task<bool> DeleteUserAsync(int userId);

        Task<List<UserListDTO>> GetAllUsersAsync();

        Task<UserUpdateDTO> GetUserByIdAsync(int userId);
    }
}
