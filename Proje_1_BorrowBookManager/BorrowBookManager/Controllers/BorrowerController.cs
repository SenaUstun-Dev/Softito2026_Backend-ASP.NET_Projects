using BorrowBookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BorrowBookManager.Controllers
{
    public class BorrowerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        // LIST
        public async Task<IActionResult> Index()
        {
            // Veriyi çekiyoruz
            var borrowers = await _context.Borrowers.Include(b => b.Book).ToListAsync();

            // Çektiğimiz 'borrowers' listesini View'a parametre olarak fırlatıyoruz!
            return View(borrowers);
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var borrower = await _context.Borrowers
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BorrowerId == id);

            if (borrower == null) return NotFound();

            return View(borrower);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title");
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Borrower borrower)
        {
            if (ModelState.IsValid)
            {
                _context.Add(borrower);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", borrower.BookId);
            return View(borrower);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var borrower = await _context.Borrowers.FindAsync(id);
            if (borrower == null) return NotFound();

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", borrower.BookId);
            return View(borrower);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Borrower borrower)
        {
            if (id != borrower.BorrowerId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(borrower);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", borrower.BookId);
            return View(borrower);
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var borrower = await _context.Borrowers
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BorrowerId == id);

            if (borrower == null) return NotFound();

            return View(borrower);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrower = await _context.Borrowers.FindAsync(id);

            if (borrower != null)
            {
                _context.Borrowers.Remove(borrower);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}