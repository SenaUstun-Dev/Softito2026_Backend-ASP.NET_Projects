using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeGiysem.Data;
using NeGiysem.Models;

namespace NeGiysem.Controllers
{
    public class WardrobeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WardrobeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult WardrobeList(int? userId)
        {
            // Veritabanı sorgusunu başlatıyor ve ilişkili kıyafetleri Include ediyoruz
            var query = _context.Wardrobes
                .Include(w => w.ClothingWardrobes)
                    .ThenInclude(cw => cw.Clothing)
                .AsQueryable();

            if (userId.HasValue && userId.Value > 0)
            {
                query = query.Where(w => w.UserId == userId.Value);
            }

            // Verileri frontend'in beklediği JSON formatına projekte ediyoruz (Kıyafetler dahil)
            var list = query.Select(w => new {
                wardrobeId = w.WardrobeId,
                name = w.Name,
                userName = w.User != null ? w.User.FullName : "No User",
                // Dolabın içindeki kıyafetleri de listeye ekliyoruz
                clothes = w.ClothingWardrobes.Select(cw => new {
                    name = cw.Clothing.Name,
                    type = cw.Clothing.Type,
                    color = cw.Clothing.Color,
                    imagePath = cw.Clothing.ImagePath
                }).ToList()
            }).ToList();

            return Json(list);
        }

        public JsonResult UserList()
        {
            return Json(_context.Users.ToList());
        }

        [HttpPost]
        public JsonResult AddWardrobe(Wardrobe wardrobe)
        {
            _context.Wardrobes.Add(wardrobe);
            _context.SaveChanges();

            return Json(true);
        }

        public JsonResult Edit(int id)
        {
            var wardrobe = _context.Wardrobes.Find(id);

            return Json(wardrobe);
        }

        [HttpPost]
        public JsonResult Update(Wardrobe wardrobe)
        {
            _context.Wardrobes.Update(wardrobe);
            _context.SaveChanges();

            return Json(true);
        }

        public JsonResult Delete(int id)
        {
            var wardrobe = _context.Wardrobes.Find(id);

            if (wardrobe != null)
            {
                _context.Wardrobes.Remove(wardrobe);
                _context.SaveChanges();
            }

            return Json(true);
        }
    }
}