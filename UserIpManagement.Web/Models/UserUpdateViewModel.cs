namespace UserIpManagement.Web.Models
{
    public class UserUpdateViewModel
    {
        public int UserId { get; set; }

        public DateTime Birthdate { get; set; }

        public string Address { get; set; } = string.Empty;

        // List of allowed IPs
        public List<string> AllowedIps { get; set; } = new();
    }
}
