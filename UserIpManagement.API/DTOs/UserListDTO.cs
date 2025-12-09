using UserIpManagement.API.Models;
using System.ComponentModel.DataAnnotations;

namespace UserIpManagement.API.DTOs
{
    public class UserListDTO
    {
        public int UserId { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public DateTime Birthdate { get; set; }

        public List<string> AllowedIps { get; set; } = new List<string>();
    }

}
