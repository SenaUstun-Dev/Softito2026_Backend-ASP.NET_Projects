using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BorrowBookManager.Models
{
    public class Borrower
    {
        [Key]
        public int BorrowerId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public DateTime BorrowDate { get; set; }

        // Foreign Key
        [ForeignKey("BookId")]
        public int BookId { get; set; }
        // Navigation Property
        public Book? Book { get; set; }
    }
}
