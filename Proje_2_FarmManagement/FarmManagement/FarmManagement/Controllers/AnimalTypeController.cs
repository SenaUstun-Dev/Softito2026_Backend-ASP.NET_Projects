using FarmManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// using FarmManagement.Models; // Veritabanı bağlamı (Context) ve Modellerinin olduğu klasörü eklemelisin

namespace FarmManagement.Controllers
{
    public class AnimalTypeController : Controller
    {
        private readonly AppDbContext _context; // Veritabanı context ismini prorene göre güncelle

        public AnimalTypeController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Tüm Hayvan Türlerini Listele
        public async Task<IActionResult> Index()
        {
            var animalTypes = await _context.AnimalTypes.ToListAsync();
            return View(animalTypes);
        }

        // CREATE: Ekleme Sayfası (Get)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Veritabanına Ekle (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnimalType animalType)
        {
            ModelState.Remove("Animals");
            if (ModelState.IsValid)
            {
                _context.Add(animalType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // UPDATE: Güncelleme Sayfası (Get)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animalType = await _context.AnimalTypes.FindAsync(id);
            if (animalType == null) return NotFound();

            return View(animalType);
        }

        // UPDATE: Veritabanında Güncelle (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnimalType animalType)
        {
            if (id != animalType.Id) return NotFound();

            ModelState.Remove("Animals");
            if (ModelState.IsValid)
            {
                _context.Update(animalType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return BadRequest(string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        // DELETE: Silme Onay Sayfası VEYA Direkt Silme İle Tetiklenen Link (Get)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var animalType = await _context.AnimalTypes.FindAsync(id);
            if (animalType == null) return NotFound();

            return View(animalType);
        }

        // DELETE: Veritabanından Sil (Post)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animalType = await _context.AnimalTypes.FindAsync(id);
            if (animalType != null)
            {
                _context.AnimalTypes.Remove(animalType);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetAnimalTypesJson()
        {
            var types = await _context.AnimalTypes
                .Select(t => new { id = t.Id, animalType1 = t.AnimalType1 })
                .ToListAsync();
            return Json(types);
        }
    }
}