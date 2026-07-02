using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamGamePlatform.Model
{
    public class Game
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Oyun adı zorunludur.")]
        [MaxLength(100)]
        [Display(Name = "Oyun Adı")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
        [Display(Name = "Fiyat")]
        public double Price { get; set; }

        [Display(Name = "Kapak Resmi")]
        public string? HeaderImage { get; set; }

        [Required(ErrorMessage = "Yayınlanma tarihi zorunludur.")]
        [Display(Name = "Yayınlanma Tarihi")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [MaxLength(100)]
        [Display(Name = "Yayıncı")]
        public string? Publisher { get; set; }

        [MaxLength(100)]
        [Display(Name = "Yapımcı")]
        public string? Developer { get; set; }

        [Display(Name = "Aktif Mi?")]
        public bool IsActive { get; set; } = true;

        // Foreign Key
        [ForeignKey("CategoryId")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // Navigation Properties
        public ICollection<Library>? Libraries { get; set; }
        public ICollection<PurchaseTransaction>? PurchaseTransactions { get; set; }
        public ICollection<GameReview>? GameReviews { get; set; }
    }
}
