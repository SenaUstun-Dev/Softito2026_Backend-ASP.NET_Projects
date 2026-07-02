using Dapper;
using Dapper_MagicShop.Context;
using Dapper_MagicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Dapper_MagicShop.Controllers
{
    [Authorize] // Giriş zorunlu
    public class WitchController : Controller
    {
        private readonly MagicShopDbContext _context;

        public WitchController(MagicShopDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. ÖĞRETMENLERİ LİSTELE (/Witch/Teachers)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Teachers()
        {
            // Prosedürden gelen verileri Teacher modeliyle eşleştiriyoruz
            var teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View(teachers);
        }

        // ==========================================
        // 2. ÖĞRENCİLERİ LİSTELE (/Witch/Students)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Students()
        {
            // Öğrenci modeline özel MentorName alanı da prosedürden otomatik dolacak
            // Bunun için Student modeline 'public string MentorName { get; set; }' ekleyebilirsin
            var students = await _context.ListelemeAsync<Student>("sp_GetAllStudents");
            return View(students);
        }

        // ==========================================
        // ÖĞRENCİYE ÖĞRETMEN (MENTOR) ATAMA
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> AssignMentor(int studentId)
        {
            ViewBag.StudentId = studentId;

            var students = await _context.ListelemeAsync<Student>("sp_GetAllStudents");
            var student = students.FirstOrDefault(s => s.Id == studentId);
            ViewBag.StudentName = student != null ? student.FullName : "Unknown Apprentice";

            ViewBag.Mentors = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignMentor(int studentId, int mentorId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@StudentId", studentId);
            parameters.Add("@MentorId", mentorId);

            await _context.ExecuteReturnAsync("sp_AssignMentor", parameters);
            return RedirectToAction("Students");
        }

        // ==========================================
        // CADILARI ATÖLYEYE ATAMA (Teacher veya Student fark etmez)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> AssignAtelier(int witchId)
        {
            ViewBag.WitchId = witchId;

            var teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            var teacher = teachers.FirstOrDefault(t => t.Id == witchId);
            if (teacher != null)
            {
                ViewBag.WitchName = teacher.FullName;
            }
            else
            {
                var students = await _context.ListelemeAsync<Student>("sp_GetAllStudents");
                var student = students.FirstOrDefault(s => s.Id == witchId);
                ViewBag.WitchName = student != null ? student.FullName : "Unknown Witch";
            }

            ViewBag.Ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignAtelier(int witchId, int atelierId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@WitchId", witchId);
            parameters.Add("@AtelierId", atelierId);

            await _context.ExecuteReturnAsync("sp_AssignWitchToAtelier", parameters);

            // İşlem bittikten sonra genel bir listeye yönlendir
            return RedirectToAction("Teachers");
        }
    }
}