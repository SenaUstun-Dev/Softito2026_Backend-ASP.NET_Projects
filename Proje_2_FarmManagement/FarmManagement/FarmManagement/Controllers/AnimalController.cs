using FarmManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmManagement.Controllers
{
    public class AnimalController : Controller
    {
        private readonly AppDbContext _context;

        public AnimalController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Hayvanları Türleriyle Birlikte Listele (Include ile Join yapıyoruz)
        public async Task<IActionResult> Index()
        {
            var animals = await _context.Animals.Include(a => a.AnimalType).ToListAsync();
            return View(animals);
        }

        // CREATE: Ekleme Sayfası (Get)
        public IActionResult Create()
        {
            // Dropdown listesi için hayvan türlerini çekiyoruz
            ViewBag.AnimalTypeId = new SelectList(_context.AnimalTypes, "Id", "AnimalType1");
            return View();
        }

        // CREATE: Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal)
        {
            ModelState.Remove("AnimalType");
            if (ModelState.IsValid)
            {
                _context.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // UPDATE: Güncelleme Sayfası (Get)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();

            ViewBag.AnimalTypeId = new SelectList(_context.AnimalTypes, "Id", "AnimalType1", animal.AnimalTypeId);
            return View(animal);
        }

        // UPDATE: Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id) return NotFound();

            ModelState.Remove("AnimalType");
            if (ModelState.IsValid)
            {
                _context.Update(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // DELETE: Get
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animals.Include(a => a.AnimalType).FirstOrDefaultAsync(m => m.Id == id);
            if (animal == null) return NotFound();

            return View(animal);
        }

        // DELETE: Post
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null)
            {
                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}