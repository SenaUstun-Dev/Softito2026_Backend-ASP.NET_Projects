using System.ComponentModel.DataAnnotations;

namespace SetflixMVC.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public string Genre { get; set; }

        public int ReleaseYear { get; set; }

        public int DurationMinutes { get; set; } // Film süresi

        public double ImdbRating { get; set; }

        public string VideoUrl { get; set; } // Filmin oynatılacağı link

        public string CoverImageUrl { get; set; } // Afiş resmi linki


    }
}
