using FarmManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManagement.Controllers
{
    public class FeedStockController : Controller
    {
        private readonly AppDbContext _context;

        public FeedStockController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        public async Task<IActionResult> Index()
        {
            return View(await _context.FeedStocks.ToListAsync());
        }

        // CREATE: Get
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FeedStock feedStock)
        {
            if (ModelState.IsValid)
            {
                _context.Add(feedStock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // UPDATE: Get
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var feedStock = await _context.FeedStocks.FindAsync(id);
            if (feedStock == null) return NotFound();

            return View(feedStock);
        }

        // UPDATE: Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FeedStock feedStock)
        {
            if (id != feedStock.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(feedStock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // DELETE: Get
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var feedStock = await _context.FeedStocks.FindAsync(id);
            if (feedStock == null) return NotFound();

            return View(feedStock);
        }

        // DELETE: Post
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feedStock = await _context.FeedStocks.FindAsync(id);
            if (feedStock != null)
            {
                _context.FeedStocks.Remove(feedStock);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}