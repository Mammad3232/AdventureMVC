using Microsoft.AspNetCore.Identity;

namespace bilet_tekrar15.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName {  get; set; }
        public bool IsActivated { get; set; }
    }
}
