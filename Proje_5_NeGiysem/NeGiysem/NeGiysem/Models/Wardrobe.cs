using System.ComponentModel.DataAnnotations;

namespace NeGiysem.Models
{
    public class Wardrobe
    {
        public int WardrobeId { get; set; }

        [Required]
        public string Name { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public List<ClothingWardrobe>? ClothingWardrobes { get; set; }
    }
}