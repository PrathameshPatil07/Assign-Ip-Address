using UserIpManagement.API.Services.Interfaces;
using UserIpManagement.API.Models;
using UserIpManagement.API.DTOs;
using UserIpManagement.API.Repositories.Interfaces;
using UserIpManagement.API.Services.Interfaces;

namespace UserIpManagement.API.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordService _passwordService;

        public UserService(IUserRepository repo, IPasswordService passwordService)
        { 
            
            _repo = repo;
            _passwordService = passwordService;

        }

        // Create User

        public async Task<UserListDTO> CreateUserAsync(UserCreateDTO userCreateDTO)
        {

            //check unique user and email

            var unique= await _repo.CheckUniqueUsernameEmailAsync(null, userCreateDTO.Username, userCreateDTO.Email);

            if (unique.UserExistsAsync)
            {
                throw new Exception("Username already exists.");
            }

            if (unique.EmailExistAsync)
            {
                throw new Exception("Email already exists.");
            }

            //hash password

            string salt = _passwordService.GenerateSalt();
            string hash = _passwordService.HashPassword(userCreateDTO.Password, salt);

            //map dto to model

            var user = new User
            {
                Username = userCreateDTO.Username,
                Email = userCreateDTO.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Birthdate = userCreateDTO.Birthdate,
                Address = userCreateDTO.Address,
            };

            //Save to database
            int UserId = await _repo.CreateUserAsync(user, userCreateDTO.AllowedIps);

            //return UserListDTO

            return new UserListDTO
            {
                UserId = UserId,
                Username = userCreateDTO.Username,
                Email = userCreateDTO.Email,
                Birthdate = userCreateDTO.Birthdate,
                AllowedIps = userCreateDTO.AllowedIps
            };

         }

        //update user

        public async Task<UserListDTO> UpdateUserAsync(UserUpdateDTO userUpdateDTO)
        {

            var existingUser = await _repo.GetUserByIdAsync(userUpdateDTO.UserId);

            if (existingUser == null)
            {
                throw new Exception("User not found.");
            }

            var user = new User
            {
                UserId = userUpdateDTO.UserId,
                Username = existingUser.Username,
                Email = existingUser.Email,
                PasswordHash = existingUser.PasswordHash,
                PasswordSalt = existingUser.PasswordSalt,
                Birthdate = userUpdateDTO.Birthdate ?? existingUser.Birthdate,
                Address = userUpdateDTO.Address ?? existingUser.Address
            };

            //Update in database

            await _repo.UpdateUserAsync(user, userUpdateDTO.AllowedIps ?? new List<string>());

            //return UserListDTO

            return new UserListDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Birthdate = user.Birthdate,
                AllowedIps = userUpdateDTO.AllowedIps ?.ToList() ?? new List<string>()
            };


        }
        // Delete User

        public async Task<bool> DeleteUserAsync(int userId)
        { 
            return await _repo.DeleteUserASync(userId);
        }

        // Get All Users
        public async Task<List<UserListDTO>> GetAllUsersAsync()
        { 
            var users = await _repo.GetAllUsersAsync();

            return users.Select(user => new UserListDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Birthdate = user.Birthdate,
                AllowedIps = user.AllowedIps.Select(ip => ip.AllowedIp).ToList()
            }).ToList();
        }

        // Get User By Id

        public async Task<UserUpdateDTO> GetUserByIdAsync(int userId)
        {

            var user = await _repo.GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            return new UserUpdateDTO
            {
                UserId = user.UserId,
                Birthdate = user.Birthdate,
                Address = user.Address,
                AllowedIps = user.AllowedIps.Select(ip => ip.AllowedIp).ToList()
            };

        }


    }
}
