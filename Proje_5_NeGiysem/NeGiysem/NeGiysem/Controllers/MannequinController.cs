using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeGiysem.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NeGiysem.Controllers
{
    public class MannequinController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MannequinController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // 1. YENİ: Manken ekranındaki Kullanıcı Dropdown'ını doldurur
        [HttpGet]
        public async Task<IActionResult> UserList()
        {
            var users = await _context.Users
                .Select(u => new { userId = u.UserId, fullName = u.FullName })
                .ToListAsync();
            return Ok(users);
        }

        // 2. GÜNCELLENDİ: Sadece seçilen kullanıcıya ait dolapları getirir
        [HttpGet]
        public async Task<IActionResult> WardrobeList(int userId)
        {
            var wardrobes = await _context.Wardrobes
                .Where(w => w.UserId == userId) // Filtreleme eklendi
                .Select(w => new { wardrobeId = w.WardrobeId, name = w.Name })
                .ToListAsync();
            return Ok(wardrobes);
        }

        // Seçilen dolabın giysilerini getiren filtreleme algoritması (Aynen kalıyor)
        [HttpGet]
        public async Task<IActionResult> GetClothes(int wardrobeId)
        {
            var clothes = await _context.ClothingWardrobes
                .Where(cw => cw.WardrobeId == wardrobeId)
                .Include(cw => cw.Clothing)
                .Where(cw => cw.Clothing != null)
                .Select(cw => new {
                    clothingId = cw.Clothing.ClothingId,
                    name = cw.Clothing.Name,
                    type = cw.Clothing.Type,
                    imagePath = cw.Clothing.ImagePath
                })
                .ToListAsync();

            return Ok(clothes);
        }

        [HttpPost]
        public IActionResult ExportMannequinPdf([FromBody] List<int> clothingIds) // AJAX'tan gelen veriyi yakalamak için
        {
            // 1. Veritabanından seçilen kıyafetleri çek
            var selectedClothes = _context.Clothings
                .Where(c => clothingIds.Contains(c.ClothingId))
                .ToList();

            // 2. QuestPDF ile dökümanı oluştur
            var pdfDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.Header().Text("Manken Kombin Raporu").SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().PaddingTop(1, Unit.Centimetre).Column(column =>
                    {
                        foreach (var item in selectedClothes)
                        {
                            column.Item().Row(row =>
                            {
                                // Solda resim
                                row.ConstantItem(100).Padding(5).Column(c => {
                                    if (!string.IsNullOrEmpty(item.ImagePath))
                                    {
                                        // wwwroot klasöründeki dosya yolunu bul
                                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", item.ImagePath.TrimStart('/'));
                                        if (System.IO.File.Exists(path))
                                            c.Item().Image(path).FitArea();
                                        else
                                            c.Item().Text("Resim Yok").FontSize(8);
                                    }
                                });

                                // Sağda detaylar
                                row.RelativeItem().Padding(5).Column(c =>
                                {
                                    c.Item().Text(item.Type).FontSize(14).SemiBold();
                                    c.Item().Text($"Ad: {item.Name}");
                                    c.Item().Text($"Renk: {item.Color}");
                                    c.Item().Text($"Uzunluk: {item.Length}");
                                });
                            });
                            // Her kıyafet arasına çizgi
                            column.Item().Padding(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        }
                    });

                    page.Footer().AlignCenter().Text(x => { x.CurrentPageNumber(); });
                });
            });

            // 3. PDF'i indir
            return File(pdfDocument.GeneratePdf(), "application/pdf", "Kombin_Raporu.pdf");
        }
    }





}
