using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineLectureManagement.Data;
using OnlineLectureManagement.Model.Models;

namespace OnlineLectureManagement.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        // GET: User/Create
        public IActionResult Create()
        {
            // Dropdown listesini dolduruyoruz
            ViewBag.ProgramList = new SelectList(_context.Programs, "ProgramId", "ProgramName");
            return View();
        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user, int? selectedProgramId)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges(); // Önce UserId oluşması için kaydediyoruz

                // EĞER PROGRAM SEÇİLDİYSE (Zorunlu değil, seçildiyse çalışır)
                if (selectedProgramId.HasValue)
                {
                    var programUser = new ProgramUser
                    {
                        UserId = user.UserId,
                        ProgramId = selectedProgramId.Value
                    };
                    _context.ProgramUsers.Add(programUser);
                    _context.SaveChanges();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.ProgramList = new SelectList(_context.Programs, "ProgramId", "ProgramName");
            return View(user);
        }

        // GET: User/Edit/5
        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            // Kullanıcının şu anki aktif program ID'sini buluyoruz (varsa)
            var currentProgramId = _context.ProgramUsers
                .FirstOrDefault(pu => pu.UserId == id)?.ProgramId;

            ViewBag.ProgramList = new SelectList(_context.Programs, "ProgramId", "ProgramName", currentProgramId);
            ViewBag.SelectedProgramId = currentProgramId; // View tarafında seçili gelsin diye

            return View(user);
        }

        // POST: User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User user, int? selectedProgramId)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Update(user);

                // Eski program eşleşmesini temizle (Çoka çok esnekliğini korumak veya tekli yönetmek için)
                var oldRecords = _context.ProgramUsers.Where(pu => pu.UserId == user.UserId);
                _context.ProgramUsers.RemoveRange(oldRecords);

                // Yeni bir program seçildiyse ekle
                if (selectedProgramId.HasValue)
                {
                    _context.ProgramUsers.Add(new ProgramUser
                    {
                        UserId = user.UserId,
                        ProgramId = selectedProgramId.Value
                    });
                }

                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ProgramList = new SelectList(_context.Programs, "ProgramId", "ProgramName", selectedProgramId);
            return View(user);
        }

        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
