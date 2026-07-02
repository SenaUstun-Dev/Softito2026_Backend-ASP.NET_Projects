namespace Dapper_MagicShop.Models
{
    public class Student : Witch
    {
        public Student()
        {
            Role = "Student";
        }

        public int? MentorId { get; set; } // Bağlı olduğu öğretmen ID'si
        public string? MentorName { get; set; } // Akıl hocası adı (SP'den join ile gelecek)
        public Teacher Mentor { get; set; } // Akıl hocası nesnesi
    }
}