using BorrowBookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BorrowBookManager.Controllers
{
    public class AuthorController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AuthorController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Loads the page
        public async Task<IActionResult> Index()
        {
            var authors = await _context.Authors.ToListAsync();
            return View(authors); 
        }

        //Gives details of the choosen author
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null) { return NotFound(); }

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);
            
            if (author == null) { return NotFound(); }

            return View(author);
        }

        //Returns whatever was created to see. As if you return it in Java
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Author author)
        {

            //modelinize (Model) uygulanan doğrulama kurallarına (Validation Attributes) uygun olup olmadığını kontrol eden bir özelliktir.
            if (ModelState.IsValid)
            {
                _context.Add(author);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(author);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return NotFound();

            return View(author);
        }


        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Author author)
        {
            if (id != author.AuthorId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(author);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(author);
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorId == id);

            if (author == null)
                return NotFound();

            return View(author);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


    }


}



