using Microsoft.AspNetCore.Identity;

namespace WebApplicationDewiMPA101.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
