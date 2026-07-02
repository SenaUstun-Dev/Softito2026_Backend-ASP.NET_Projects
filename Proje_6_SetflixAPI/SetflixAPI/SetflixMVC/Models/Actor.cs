using System.ComponentModel.DataAnnotations;

namespace SetflixMVC.Models
{
    public class Actor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        public DateTime BirthDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Nationality { get; set; }

        [StringLength(2000)]
        public string Biography { get; set; }

        public string ProfileImageUrl { get; set; }
    }
}
