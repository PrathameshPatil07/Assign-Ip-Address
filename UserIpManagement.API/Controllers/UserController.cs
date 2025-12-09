using UserIpManagement.API.Models;
using UserIpManagement.API.DTOs;
using UserIpManagement.API.Repositories.Interfaces;


using Microsoft.AspNetCore.Mvc;
using UserIpManagement.API.Services.Interfaces;

namespace UserIpManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        //create user endpoint

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDTO userCreateDTO)
        {

            try
            {
                var createdUser = await _userService.CreateUserAsync(userCreateDTO);

                return Ok(new { Message = "User created successfully", data = createdUser });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

        }

        //Update user endpoint

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDTO userUpdateDTO)
        {
            try
            {
                var updatedUser = await _userService.UpdateUserAsync(userUpdateDTO);
                return Ok(new { Message = "User updated successfully", data = updatedUser });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });

            }
        }

        //Delete user endpoint
        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(userId);
                if (!result)
                {
                    return NotFound(new { Message = "User not found" });
                }
                return Ok(new { Message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        //Get all users endpoint
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUser()
        {

            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

        }

        //Get user by id endpoint
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { Message = "User not found" });
                }
                return Ok(new { Message = "User retrieved successfully", data = user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

        }
    }
}
