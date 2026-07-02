using System.ComponentModel.DataAnnotations;

namespace AutomatProject.Model
{
    public class Transactions
    {
        [Key]
        public int TransactionId {  get; set; }
        public int ProductId { get; set; }

        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }
        
    }
}
