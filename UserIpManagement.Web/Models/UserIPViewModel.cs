namespace UserIpManagement.Web.Models
{
    public class UserIPViewModel
    {
        public int IpId { get; set; }
        public int UserId { get; set; }

        public string AllowedIp { get; set; } = string.Empty;

    }
}
