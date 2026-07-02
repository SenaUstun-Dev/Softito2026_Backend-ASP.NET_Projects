using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SetflixMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Required]
        public string MembershipPlan { get; set; } // Örn: "Basic", "Standard", "Premium"

        public bool IsAccountActive { get; set; } = true;
    }
}
