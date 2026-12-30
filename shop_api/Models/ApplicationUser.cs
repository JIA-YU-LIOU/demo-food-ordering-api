using Microsoft.AspNetCore.Identity;

namespace shop_api.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
    }
}
