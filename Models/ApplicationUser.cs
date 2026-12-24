using Microsoft.AspNetCore.Identity;

namespace Task5UserManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Status { get; set; } = "Unverified";

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }
    }
}