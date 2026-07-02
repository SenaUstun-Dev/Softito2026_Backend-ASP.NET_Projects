using System.ComponentModel.DataAnnotations;

namespace SetflixAPI.Model
{
    public class FAQ
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(250)]
        public string Question { get; set; }

        [StringLength(2000)]
        public string Answer { get; set; }

        public string Category { get; set; } 

    }
}
