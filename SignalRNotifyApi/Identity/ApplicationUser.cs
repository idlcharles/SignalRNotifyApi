using Microsoft.AspNetCore.Identity;

namespace SignalRNotifyApi.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
