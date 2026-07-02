using System.ComponentModel.DataAnnotations;

namespace OnlineLectureManagement.Model.Models
{
    public class CourseProgram
    {
        [Key]
        public int ProgramId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProgramName { get; set; }

        public string Description { get; set; }

        public ICollection<Lesson>? Lessons { get; set; }

        public ICollection<ProgramUser>? ProgramUsers { get; set; }
    }
}