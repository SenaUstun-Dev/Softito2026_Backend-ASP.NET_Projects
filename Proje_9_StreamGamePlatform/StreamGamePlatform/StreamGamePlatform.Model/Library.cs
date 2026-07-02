using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamGamePlatform.Model
{
    public class Library
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key - Kullanıcı
        [Display(Name = "Kullanıcı")]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        // Foreign Key - Oyun
        [Display(Name = "Oyun")]
        public int GameId { get; set; }
        [ForeignKey("GameId")]
        public Game Game { get; set; }

        [Display(Name = "Eklenme Tarihi")]
        public DateTime AcquiredDate { get; set; } = DateTime.Now;

        [Display(Name = "Oynama Süresi (Saat)")]
        public double PlayTimeHours { get; set; } = 0.0;
    }
}
