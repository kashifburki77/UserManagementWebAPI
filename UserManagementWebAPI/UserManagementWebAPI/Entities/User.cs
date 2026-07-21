using Microsoft.AspNetCore.SignalR.Protocol;

namespace UserManagementWebAPI.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string? Address { get; set; }
        public string? Contact { get; set; } = string.Empty;
    }
}
