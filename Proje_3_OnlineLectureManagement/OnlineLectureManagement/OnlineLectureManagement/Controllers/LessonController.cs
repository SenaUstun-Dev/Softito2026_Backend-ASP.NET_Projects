using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLectureManagement.Data;
using OnlineLectureManagement.Model.Models;

namespace OnlineLectureManagement.Controllers
{
    public class LessonController : Controller
    {
        private readonly AppDbContext _context;

        public LessonController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search)
        {
            ViewBag.SearchTerm = search;
            var query = _context.Lessons.Include(x => x.CourseProgram).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.LessonName.Contains(search));
            }

            var lessons = query.ToList();
            return View(lessons);
        }

        // GET: Lesson/Create
        public IActionResult Create()
        {
            // Veritabanındaki tüm programları çekip select listesine bağlıyoruz.
            // İlk parametre arka plandaki değer (ProgramId), ikinci parametre ekranda görünecek metin (ProgramName)
            ViewBag.ProgramList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Programs, "ProgramId", "ProgramName");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Lesson lesson)
        {
            if (ModelState.IsValid)
            {
                _context.Lessons.Add(lesson);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Eğer bir validasyon hatası oluşursa ve sayfa hata döndürürse, 
            // dropdown listesinin boş kalıp çökmemesi için burada tekrar dolduruyoruz.
            ViewBag.ProgramList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Programs, "ProgramId", "ProgramName", lesson.ProgramId);

            return View(lesson);
        }

        public IActionResult Edit(int id)
        {
            var lesson = _context.Lessons.Find(id);

            if (lesson == null)
                return NotFound();

            return View(lesson);
        }

        [HttpPost]
        public IActionResult Edit(Lesson lesson)
        {
            if (ModelState.IsValid)
            {
                _context.Lessons.Update(lesson);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(lesson);
        }

        public IActionResult Delete(int id)
        {
            var lesson = _context.Lessons.Find(id);

            if (lesson == null)
                return NotFound();

            _context.Lessons.Remove(lesson);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}