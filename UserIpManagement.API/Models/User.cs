using System.ComponentModel.DataAnnotations;

namespace UserIpManagement.API.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PasswordSalt { get; set; } = string.Empty;

        public DateTime Birthdate { get; set; }

        public string Address { get; set; } = string.Empty;

        public ICollection<UserIp> AllowedIps { get; set; } = new List<UserIp>();
    }

}
