using System.Collections.Generic;

namespace SetflixMVC.Models
{
    public class GenreStatItem
    {
        public string Genre { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ReportViewModel
    {
        public int TotalMovies { get; set; }
        public double AverageImdbRating { get; set; }
        public int TotalDurationMinutes { get; set; }

        public List<GenreStatItem> GenreDistribution { get; set; } = new();
    }
}
