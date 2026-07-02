using System.Collections.Generic;

namespace NeGiysem.Models
{
    public class StatItem
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ReportViewModel
    {
        public int TotalClothings { get; set; }
        public int TotalWardrobes { get; set; }
        public int TotalUsers { get; set; }

        public List<StatItem> TypeDistribution { get; set; } = new();
        public List<StatItem> ColorDistribution { get; set; } = new();
    }
}
