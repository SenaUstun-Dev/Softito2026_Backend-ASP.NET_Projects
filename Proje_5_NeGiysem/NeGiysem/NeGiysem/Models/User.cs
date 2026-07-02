using System.ComponentModel.DataAnnotations;

namespace NeGiysem.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public List<Wardrobe>? Wardrobes { get; set; }

        public List<Clothing>? Clothings { get; set; }
    }
}