using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamGamePlatform.Data.Repository;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace StreamGamePlatform.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public ReportController(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public IActionResult Index()
        {
            // ==========================================
            // 1. Join & GroupBy & Sum & Average & Count (Kategori Bazlı Gelir Raporu)
            // ==========================================
            var categoryRevenue = _context.PurchaseTransactions
                .Include(t => t.Game)
                .ThenInclude(g => g.Category)
                .AsNoTracking()
                .GroupBy(t => t.Game.Category.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalRevenue = g.Sum(x => x.PricePaid),
                    AveragePrice = g.Average(x => x.PricePaid),
                    TotalSalesCount = g.Count()
                }).ToList();
            ViewBag.CategoryRevenue = categoryRevenue;

            // ==========================================
            // 2. OrderBy & ThenBy & Take (En Popüler 5 Oyun)
            // ==========================================
            var topGames = _context.Libraries
                .Include(l => l.Game)
                .AsNoTracking()
                .GroupBy(l => new { l.Game.Id, l.Game.Title })
                .Select(g => new
                {
                    GameTitle = g.Key.Title,
                    OwnerCount = g.Count(),
                    TotalPlayTime = g.Sum(x => x.PlayTimeHours)
                })
                .OrderByDescending(x => x.OwnerCount)
                .ThenByDescending(x => x.TotalPlayTime)
                .Take(5)
                .ToList();
            ViewBag.TopGames = topGames;

            // ==========================================
            // 3. Max & Min (Fiyat İstatistikleri)
            // ==========================================
            var allGames = _unitOfWork.Game.GetAll();
            if (allGames.Any())
            {
                ViewBag.MaxPrice = allGames.Max(g => g.Price);
                ViewBag.MinPrice = allGames.Min(g => g.Price);
            }
            else
            {
                ViewBag.MaxPrice = 0;
                ViewBag.MinPrice = 0;
            }

            // ==========================================
            // 4. Any & All (Kontrol Raporları)
            // ==========================================
            ViewBag.HasFreeGames = allGames.Any(g => g.Price == 0);
            ViewBag.AllGamesActive = allGames.Any() ? allGames.All(g => g.IsActive) : true;

            // ==========================================
            // 5. First & FirstOrDefault (En Pahalı Oyun)
            // ==========================================
            ViewBag.MostExpensiveGame = allGames.OrderByDescending(g => g.Price).FirstOrDefault();

            // ==========================================
            // 6. Distinct (Benzersiz Yayıncılar)
            // ==========================================
            ViewBag.UniquePublishers = allGames
                .Where(g => g.Publisher != null)
                .Select(g => g.Publisher)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            // ==========================================
            // 7. Where & Contains & StartsWith & EndsWith (Filtreleme Örnekleri)
            // ==========================================
            ViewBag.ActiveGamesCount = allGames.Where(g => g.IsActive).Count();

            // ==========================================
            // 8. Skip & Take (Son 5 Satın Alma İşlemi)
            // ==========================================
            var recentTransactions = _unitOfWork.PurchaseTransaction
                .GetAll(includeProperties: "Game,User")
                .OrderByDescending(t => t.PurchaseDate)
                .Take(5)
                .ToList();
            ViewBag.RecentTransactions = recentTransactions;

            // ==========================================
            // 9. Sum (Toplam Platform Cirosu)
            // ==========================================
            var allTransactions = _unitOfWork.PurchaseTransaction.GetAll();
            ViewBag.TotalRevenue = allTransactions.Any() ? allTransactions.Sum(t => t.PricePaid) : 0;
            ViewBag.TotalTransactionCount = allTransactions.Count();

            // ==========================================
            // 10. Toplam Kullanıcı ve Oyun Sayısı
            // ==========================================
            ViewBag.TotalGameCount = allGames.Count();
            ViewBag.TotalCategoryCount = _unitOfWork.Category.GetAll().Count();

            return View();
        }

        // ==========================================
        // 11. EPPlus ile Excel Raporu Çıktısı Alınması
        // ==========================================
        public IActionResult ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("StreamGamePlatform");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Kategori Raporu");

                // Tablo Başlıkları
                worksheet.Cells[1, 1].Value = "Kategori Adı";
                worksheet.Cells[1, 2].Value = "Toplam Satış Adedi";
                worksheet.Cells[1, 3].Value = "Ortalama Fiyat";
                worksheet.Cells[1, 4].Value = "Toplam Gelir (Ciro)";

                using (var headerRange = worksheet.Cells[1, 1, 1, 4])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Verileri Getir
                var categoryRevenue = _context.PurchaseTransactions
                    .Include(t => t.Game)
                    .ThenInclude(g => g.Category)
                    .AsNoTracking()
                    .GroupBy(t => t.Game.Category.Name)
                    .Select(g => new
                    {
                        CategoryName = g.Key,
                        TotalRevenue = g.Sum(x => x.PricePaid),
                        AveragePrice = g.Average(x => x.PricePaid),
                        TotalSalesCount = g.Count()
                    }).ToList();

                int row = 2;
                foreach (var item in categoryRevenue)
                {
                    worksheet.Cells[row, 1].Value = item.CategoryName;
                    worksheet.Cells[row, 2].Value = item.TotalSalesCount;
                    worksheet.Cells[row, 3].Value = item.AveragePrice;
                    worksheet.Cells[row, 4].Value = item.TotalRevenue;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Stream_Platform_Gelir_Raporu.xlsx");
            }
        }

        // ==========================================
        // 12. QuestPDF ile PDF Raporu Çıktısı Alınması
        // ==========================================
        public IActionResult ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var allGames = _unitOfWork.Game.GetAll();
            var allTransactions = _unitOfWork.PurchaseTransaction.GetAll();
            double totalRevenue = allTransactions.Any() ? allTransactions.Sum(t => t.PricePaid) : 0;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("STREAM PLATFORM RAPORU")
                        .SemiBold().FontSize(22).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Platform Genel İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Oyun Sayısı: {allGames.Count()}");
                            x.Item().Text($"Toplam Satış Adedi: {allTransactions.Count()}");
                            x.Item().Text($"Toplam Platform Cirosu: {totalRevenue:C2}");

                            x.Item().PaddingTop(20).Text("Bu rapor QuestPDF kullanılarak otomatik üretilmiştir.").Italic();
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                        });
                });
            });

            using (var stream = new MemoryStream())
            {
                document.GeneratePdf(stream);
                return File(stream.ToArray(), "application/pdf", "Stream_Platform_Genel_Raporu.pdf");
            }
        }
    }
}
