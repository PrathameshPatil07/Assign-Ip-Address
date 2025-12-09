namespace UserIpManagement.API.DTOs
{
    public class UserIPDTO
    {
        public int IpId { get; set; }
        public int UserId { get; set; }
        public string AllowedIp { get; set; } = string.Empty;
    }
}
