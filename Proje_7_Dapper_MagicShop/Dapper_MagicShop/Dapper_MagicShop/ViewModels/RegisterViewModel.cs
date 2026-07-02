using System.ComponentModel.DataAnnotations;

namespace Dapper_MagicShop.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "Teacher" or "Student"
    }
}
