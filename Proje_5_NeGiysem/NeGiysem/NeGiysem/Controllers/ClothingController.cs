using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeGiysem.Data;
using NeGiysem.Models;
using NeGiysem.Models.Dtos;

namespace NeGiysem.Controllers
{
    public class ClothingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClothingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // 1. Giysileri Dolap İsimleriyle Birlikte Listeleme API'si
        [HttpGet]
        public JsonResult ClothingList(int? userId, string type)
        {
            var query = _context.Clothings.AsQueryable();

            // 1. User Filtresi (Seçiliyse)
            if (userId.HasValue && userId.Value > 0)
            {
                query = query.Where(c => c.UserId == userId.Value);
            }

            // 2. Type Filtresi (Seçiliyse - User'dan tamamen bağımsız çalışabilir)
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(c => c.Type == type);
            }

            var list = query.Select(c => new {
                clothingId = c.ClothingId,
                name = c.Name,
                type = c.Type,
                color = c.Color,
                length = c.Length,
                userName = c.User != null ? c.User.FullName : "No User",
                wardrobeNames = string.Join(", ", c.ClothingWardrobes.Select(cw => cw.Wardrobe.Name))
            }).ToList();

            return Json(list);
        }

        // 2. Yeni Giysi Ekleme ve Seçilen Dolaplara Atama API'si
        [HttpPost]
        public async Task<JsonResult> AddClothing([FromForm] ClothingUploadDto dto)
        {
            string savedRelativePath = "/images/no-image.png"; // Varsayılan görsel

            // 1. Bilgisayardan dosya yüklendi mi kontrolü
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                // wwwroot/images klasörünün tam disk yolunu buluyoruz
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                // Eğer klasör yoksa otomatik oluştur
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // Aynı isimde dosya yüklenirse birbirini ezmesin diye benzersiz isim veriyoruz (Guid)
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(dto.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Dosyayı sunucuya fiziksel olarak yazıyoruz
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(fileStream);
                }

                // Manken sayfasının <img src="..."> içinde okuyabileceği web adresi yolunu belirliyoruz
                savedRelativePath = "/images/" + uniqueFileName;
            }

            // 2. Veritabanına Giysiyi Ekleme
            var clothing = new Clothing
            {
                Name = dto.Name,
                Type = dto.Type,
                Color = dto.Color,
                Length = dto.Length,
                UserId = dto.UserId,
                ImagePath = savedRelativePath
            };

            _context.Clothings.Add(clothing);
            await _context.SaveChangesAsync();

            // 3. Dolap İlişkilerini (Ara Tabloyu) Doldurma
            if (dto.WardrobeIds != null)
            {
                foreach (var wId in dto.WardrobeIds)
                {
                    _context.ClothingWardrobes.Add(new ClothingWardrobe
                    {
                        ClothingId = clothing.ClothingId,
                        WardrobeId = wId
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Json(true);
        }

        // 3. Düzenleme Ekranında Seçili Dolapları Getirme API'si
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var clothing = await _context.Clothings
                .Include(c => c.ClothingWardrobes)
                .FirstOrDefaultAsync(c => c.ClothingId == id);

            if (clothing == null) return NotFound();

            // JS tarafındaki data.wardrobeIds dizisini doldurabilmek için id'leri listeliyoruz
            var result = new
            {
                clothingId = clothing.ClothingId,
                name = clothing.Name,
                type = clothing.Type,
                color = clothing.Color,
                length = clothing.Length,
                imagePath = clothing.ImagePath,
                userId = clothing.UserId,
                wardrobeIds = clothing.ClothingWardrobes.Select(cw => cw.WardrobeId).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<JsonResult> Update([FromForm] ClothingUploadDto dto)
        {
            var clothing = await _context.Clothings.FindAsync(dto.ClothingId);
            if (clothing == null) return Json(false);

            // Eğer yeni bir dosya yüklenmişse eski dosyayı ezip yenisini kaydedelim
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(dto.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(fileStream);
                }

                clothing.ImagePath = "/images/" + uniqueFileName;
            }
            // Yeni dosya seçilmediyse eski ImagePath'ini korumaya devam eder, değişmez.

            clothing.Name = dto.Name;
            clothing.Type = dto.Type;
            clothing.Color = dto.Color;
            clothing.Length = dto.Length;
            clothing.UserId = dto.UserId;

            _context.Clothings.Update(clothing);

            // Ara tablo (Dolap ilişkileri) güncelleme kodlarınız buraya gelecektir...
            // (Önceki sil-yeniden ekle mantığı)

            await _context.SaveChangesAsync();
            return Json(true);
        }
        // Yardımcı Dropdown API'leri (custom.js içerisindeki çağrılar için)
        [HttpGet]
        public async Task<IActionResult> UserList() => Ok(await _context.Users.Select(u => new { u.UserId, u.FullName }).ToListAsync());

        [HttpGet]
        public JsonResult WardrobeList()
        {
            var wardrobes = _context.Wardrobes.Select(w => new {
                wardrobeId = w.WardrobeId,
                name = w.Name,
                userId = w.UserId // Redirect ederken kime ait olduğunu bilmek için şart
            }).ToList();

            return Json(wardrobes);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var clothing = await _context.Clothings.FindAsync(id);
            if (clothing == null) return NotFound();

            // Önce bağlı ara tablo verilerini silmek güvenlidir (Cascade silme açık değilse hata vermesin diye)
            var links = _context.ClothingWardrobes.Where(cw => cw.ClothingId == id);
            _context.ClothingWardrobes.RemoveRange(links);

            _context.Clothings.Remove(clothing);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}