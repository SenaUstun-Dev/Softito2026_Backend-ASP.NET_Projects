using System.ComponentModel.DataAnnotations;

namespace SetflixMVC.Models
{
    public class TVShow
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

        public int StartYear { get; set; }

        public int EndYear { get; set; } // Devam ediyorsa 0 veya null bırakılabilir

        public int SeasonCount { get; set; }

        public int TotalEpisodes { get; set; }

        public double ImdbRating { get; set; }

        public string CoverImageUrl { get; set; }
    }
}
