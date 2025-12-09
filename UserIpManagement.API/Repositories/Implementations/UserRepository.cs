using UserIpManagement.API.Models;
using UserIpManagement.API.Repositories.Interfaces;
using Dapper;
using UserIpManagement.API.Data;

namespace UserIpManagement.API.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;
        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        
        // CREATE USER
        public async Task<int> CreateUserAsync(User user, List<string> allowedIps)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UserId", null);
            parameters.Add("@Username", user.Username);
            parameters.Add("@Email", user.Email);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@PasswordSalt", user.PasswordSalt);
            parameters.Add("@Birthdate", user.Birthdate);
            parameters.Add("@Address", user.Address);
            parameters.Add("@AllowedIps", string.Join(",", allowedIps));

            var userId = await connection.ExecuteScalarAsync<int>(
                "sp_InsertOrUpdateUserWithIPs",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return userId;
        }

        // UPDATE USER
        
        public async Task<bool> UpdateUserAsync(User user, List<string> allowedIps)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UserId", user.UserId);
            parameters.Add("@Username", user.Username); // SP ignores username on update
            parameters.Add("@Email", user.Email);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@PasswordSalt", user.PasswordSalt);
            parameters.Add("@Birthdate", user.Birthdate);
            parameters.Add("@Address", user.Address);
            parameters.Add("@AllowedIps", string.Join(",", allowedIps));

            await connection.ExecuteAsync(
                "sp_InsertOrUpdateUserWithIPs",   
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return true;
        }

        // DELETE USER
        public async Task<bool> DeleteUserASync(int userId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            await connection.ExecuteAsync(
                "sp_DeleteUser",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return true;
        }

        // GET ALL USERS
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync(
                "sp_GetAllUsers",
                commandType: System.Data.CommandType.StoredProcedure);

            List<User> users = new();

            foreach (var row in result)
            {
                List<UserIp> userIps = new();

                if (row.AllowedIps != null)
                {
                    foreach (var ip in row.AllowedIps.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        userIps.Add(new UserIp { AllowedIp = ip });
                    }
                }

                users.Add(new User
                {
                    UserId = row.UserId,
                    Username = row.Username,
                    Email = row.Email,
                    Birthdate = row.Birthdate,
                    Address = row.Address,
                    AllowedIps = userIps
                });
            }

            return users;
        }

        // GET USER BY ID (QueryMultiple)
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            using var multi = await connection.QueryMultipleAsync(
                "sp_GetUserById",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            var user = await multi.ReadFirstOrDefaultAsync<User>();
            if (user == null) return null;

            var ips = await multi.ReadAsync<UserIp>();

            user.AllowedIps = ips.ToList();

            return user;
        }

        // CHECK UNIQUE USERNAME + EMAIL
        
        public async Task<(bool UserExistsAsync, bool EmailExistAsync)> CheckUniqueUsernameEmailAsync(
            int? userId, string username, string email)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Username", username);
            parameters.Add("@Email", email);

            var result = await connection.QueryFirstAsync(
                "sp_CheckUniqueUsernameEmail",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            bool usernameExists = result.IsUsernameExists == 1;  
            bool emailExists = result.IsEmailExists == 1;        

            return (usernameExists, emailExists);
        }
    }
}
