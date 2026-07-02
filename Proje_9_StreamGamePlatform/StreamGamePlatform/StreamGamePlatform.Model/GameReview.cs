using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamGamePlatform.Model
{
    public class GameReview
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

        [Required(ErrorMessage = "Puan alanı zorunludur.")]
        [Range(1, 10, ErrorMessage = "Puan 1-10 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int Rating { get; set; }

        [Display(Name = "Yorum")]
        public string? Comment { get; set; }

        [Display(Name = "Yorum Tarihi")]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        [Display(Name = "Tavsiye Ediyor mu?")]
        public bool IsRecommended { get; set; }
    }
}
