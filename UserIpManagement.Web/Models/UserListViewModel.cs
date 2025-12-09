

namespace UserIpManagement.Web.Models
{
    public class UserListViewModel
    {

        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime Birthdate { get; set; }
        public List<string> AllowedIps { get; set; } = new();
    }
}
