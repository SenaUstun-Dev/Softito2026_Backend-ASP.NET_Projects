using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BorrowBookManager.Models
{
    public class Book
    {
        
        [Key]
        public int BookId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public int PublishYear { get; set; }

        // Foreign Key
        [ForeignKey("AuthorId")]
        public int AuthorId { get; set; }

        // Navigation Property
        public Author? Author { get; set; }
        public List<Borrower>? Borrowers { get; set; }
    }
}
