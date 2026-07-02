using System.ComponentModel.DataAnnotations;

namespace StreamGamePlatform.Model
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [MaxLength(50)]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; }

        [MaxLength(500)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // Navigation Property
        public ICollection<Game>? Games { get; set; }
    }
}
