
using Microsoft.AspNetCore.Identity;

namespace UserHub.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool IsBlocked { get; set; } = false;
    public DateTime? LastLoginAt { get; set; }
}