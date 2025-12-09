using UserIpManagement.API.Models;
using System.ComponentModel.DataAnnotations;

namespace UserIpManagement.API.DTOs
{
    public class UserUpdateDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public DateTime? Birthdate { get; set; }

        public string? Address { get; set; }

        public List<string>? AllowedIps { get; set; }
    }

}
