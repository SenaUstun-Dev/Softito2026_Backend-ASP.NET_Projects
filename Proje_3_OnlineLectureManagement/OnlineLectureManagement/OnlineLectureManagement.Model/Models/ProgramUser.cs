namespace OnlineLectureManagement.Model.Models
{
    //Many-toMany olduğu için bunu ekledik
    public class ProgramUser
    {
        public int UserId { get; set; }

        public User? User { get; set; }

        public int ProgramId { get; set; }

        public CourseProgram? CourseProgram { get; set; }
    }
}