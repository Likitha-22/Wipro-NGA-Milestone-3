using Microsoft.AspNetCore.Identity;

namespace SecureAuthAPI.Models
{
    public class AppUser : IdentityUser
    {
        public string Role { get; set; } = "User";
    }
}


