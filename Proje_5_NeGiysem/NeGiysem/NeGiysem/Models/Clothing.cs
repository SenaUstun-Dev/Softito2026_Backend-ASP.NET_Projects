using System.ComponentModel.DataAnnotations;

namespace NeGiysem.Models
{
    public class Clothing
    {
        public int ClothingId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Type { get; set; }

        public string Color { get; set; }

        public string Length { get; set; }

        public string? ImagePath { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public List<ClothingWardrobe>? ClothingWardrobes { get; set; }
    }
}