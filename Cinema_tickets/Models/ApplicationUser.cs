using Microsoft.AspNetCore.Identity;

namespace Cinema_tickets.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public string Address { get; set; }
    }
}