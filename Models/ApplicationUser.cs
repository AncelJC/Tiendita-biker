using Microsoft.AspNetCore.Identity;

namespace Tiendita_biker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
