using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamGamePlatform.Model
{
    public class PurchaseTransaction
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

        [Required]
        [Display(Name = "Ödenen Tutar")]
        public double PricePaid { get; set; }

        [Display(Name = "Satın Alma Tarihi")]
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [MaxLength(50)]
        [Display(Name = "Ödeme Yöntemi")]
        public string? PaymentMethod { get; set; }

        [MaxLength(20)]
        [Display(Name = "İşlem Durumu")]
        public string TransactionStatus { get; set; } = "Success";
    }
}
