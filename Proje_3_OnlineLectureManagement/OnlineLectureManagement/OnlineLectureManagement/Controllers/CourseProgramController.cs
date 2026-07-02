using Microsoft.AspNetCore.Mvc;
using OnlineLectureManagement.Data;
using OnlineLectureManagement.Model.Models;

namespace OnlineLectureManagement.Controllers
{
    public class CourseProgramController : Controller
    {
        private readonly AppDbContext _context;

        public CourseProgramController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Programs.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CourseProgram program)
        {
            if (ModelState.IsValid)
            {
                _context.Programs.Add(program);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(program);
        }

        public IActionResult Edit(int id)
        {
            var program = _context.Programs.Find(id);

            if (program == null)
                return NotFound();

            return View(program);
        }

        [HttpPost]
        public IActionResult Edit(CourseProgram program)
        {
            if (ModelState.IsValid)
            {
                _context.Programs.Update(program);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(program);
        }

        public IActionResult Delete(int id)
        {
            var program = _context.Programs.Find(id);

            if (program == null)
                return NotFound();

            _context.Programs.Remove(program);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
