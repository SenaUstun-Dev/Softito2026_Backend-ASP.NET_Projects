using System.ComponentModel.DataAnnotations;

namespace BorrowBookManager.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        public string Country { get; set; }

        public List<Book>? Books { get; set; }
    }
}
