namespace UserIpManagement.Web.Models
{
    public class UserCreateViewModel
    {
        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public DateTime Birthdate { get; set; }
        public string Address { get; set; } = string.Empty;

        // List of allowed IPs

        public List<string> AllowedIps { get; set; } = new();
    }
}
