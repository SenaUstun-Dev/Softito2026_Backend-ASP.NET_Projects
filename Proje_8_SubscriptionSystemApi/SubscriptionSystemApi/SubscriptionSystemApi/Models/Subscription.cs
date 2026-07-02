using System;

namespace SubscriptionSystemApi.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string SubscriptionType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        // JOIN queries when displaying subscriptions
        public string? CustomerFirstName { get; set; }
        public string? CustomerLastName { get; set; }
    }
}
