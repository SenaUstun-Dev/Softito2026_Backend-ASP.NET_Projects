using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLectureManagement.Model.Models
{
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public string LessonName { get; set; }

        public DateTime LessonDate { get; set; }

        public int ProgramId { get; set; }

        [ForeignKey("ProgramId")]
        public CourseProgram? CourseProgram { get; set; }
    }
}