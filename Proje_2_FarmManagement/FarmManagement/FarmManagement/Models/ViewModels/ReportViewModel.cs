using System;
using System.Collections.Generic;

namespace FarmManagement.Models.ViewModels
{
    public class AnimalTypeStat
    {
        public string TypeName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class FeedStockStat
    {
        public string Name { get; set; } = string.Empty;
        public int Amount { get; set; }
    }

    public class FarmReportViewModel
    {
        public int TotalAnimals { get; set; }
        public int TotalAnimalTypes { get; set; }
        public int TotalFeedStockAmount { get; set; }
        public decimal TotalProductsQuantity { get; set; }

        public List<AnimalTypeStat> AnimalTypeDistribution { get; set; } = new();
        public List<FeedStockStat> FeedStockList { get; set; } = new();
        public List<Product> ProductList { get; set; } = new();
    }
}
