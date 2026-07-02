using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SetflixMVC.Models
{
    public class AuthDbContex : IdentityDbContext<ApplicationUser>
    {
        public AuthDbContex(DbContextOptions<AuthDbContex> options): base(options)
        {
            
        }
    }
}
