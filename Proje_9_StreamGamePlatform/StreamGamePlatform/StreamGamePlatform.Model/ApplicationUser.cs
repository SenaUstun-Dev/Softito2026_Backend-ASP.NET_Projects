using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StreamGamePlatform.Model
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [MaxLength(50)]
        [Display(Name = "Ad")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [MaxLength(50)]
        [Display(Name = "Soyad")]
        public string Surname { get; set; }

        [Display(Name = "Cüzdan Bakiyesi")]
        public double WalletBalance { get; set; } = 0.0;

        [Display(Name = "Profil Fotoğrafı")]
        public string? ProfilePicture { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
