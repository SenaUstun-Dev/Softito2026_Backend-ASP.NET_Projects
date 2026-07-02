using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLectureManagement.Data;
using OnlineLectureManagement.Model.Models;

namespace OnlineLectureManagement.Controllers
{
    public class ProgramUserController : Controller
    {
        private readonly AppDbContext _context;

        public ProgramUserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var programUsers = _context.ProgramUsers
                .Include(x => x.User)
                .Include(x => x.CourseProgram)
                .ToList();

            return View(programUsers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProgramUser programUser)
        {
            if (ModelState.IsValid)
            {
                _context.ProgramUsers.Add(programUser);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(programUser);
        }

        public IActionResult Delete(int userId, int programId)
        {
            var programUser = _context.ProgramUsers
                .FirstOrDefault(x =>
                    x.UserId == userId &&
                    x.ProgramId == programId);

            if (programUser == null)
                return NotFound();

            _context.ProgramUsers.Remove(programUser);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}