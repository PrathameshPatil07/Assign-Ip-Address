using System.ComponentModel.DataAnnotations;
using UserIpManagement.API.Models;

namespace UserIpManagement.API.DTOs
{
    public class UserCreateDTO
    {
        public string Username { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }   // plain text password

        public DateTime Birthdate { get; set; }

        public string Address { get; set; }

        public List<string> AllowedIps { get; set; } = new List<string>();
    }

}
