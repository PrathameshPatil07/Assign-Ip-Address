using System.ComponentModel.DataAnnotations;

namespace UserIpManagement.API.Models
{
    public class UserIp
    {
        [Key]
        public int IpId { get; set; }

        [Required]
        public int UserId { get; set; }

        // Navigation property (optional)
        public User? User { get; set; }

        [Required]
        public string AllowedIp { get; set; } = string.Empty;
    }
}
