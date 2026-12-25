using Microsoft.AspNetCore.Identity;

namespace UserHub.Web.Models;

public enum UserStatus
{
    Unverified = 0,
    Active = 1,
    Blocked = 2
}

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Unverified;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
}