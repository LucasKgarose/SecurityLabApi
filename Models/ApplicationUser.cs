using Microsoft.AspNetCore.Identity;

namespace SecurityLab.Api.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string Department { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
