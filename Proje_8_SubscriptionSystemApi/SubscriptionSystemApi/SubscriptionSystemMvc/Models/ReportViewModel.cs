using System.Collections.Generic;

namespace SubscriptionSystemMvc.Models
{
    public class TypeStatItem
    {
        public string TypeName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ReportViewModel
    {
        public int TotalCustomers { get; set; }
        public int ActiveSubscriptions { get; set; }
        public decimal TotalRevenue { get; set; }

        public List<TypeStatItem> TypeDistribution { get; set; } = new();
    }
}
