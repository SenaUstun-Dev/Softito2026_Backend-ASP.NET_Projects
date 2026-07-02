using FarmManagement.Models;
using FarmManagement.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FarmManagement.Controllers
{
    [Authorize] // Sadece giriş yapmış kullanıcılar raporlara erişebilir
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. RAPORLAMA INDEX SAYFASI (LINQ)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var viewModel = new FarmReportViewModel();

            // 1. Toplam Hayvan Sayısı
            viewModel.TotalAnimals = await _context.Animals.CountAsync();

            // 2. Toplam Hayvan Türü Sayısı
            viewModel.TotalAnimalTypes = await _context.AnimalTypes.CountAsync();

            // 3. Toplam Yem Stoğu Miktarı
            viewModel.TotalFeedStockAmount = await _context.FeedStocks.SumAsync(f => f.Amount);

            // 4. Toplam Üretilen Ürün Miktarı
            viewModel.TotalProductsQuantity = await _context.Products.SumAsync(p => p.Quantity);

            // 5. Hayvan Türlerinin Dağılımı (Join & GroupBy LINQ)
            viewModel.AnimalTypeDistribution = await _context.Animals
                .Include(a => a.AnimalType)
                .Where(a => a.AnimalType != null)
                .GroupBy(a => a.AnimalType.AnimalType1)
                .Select(g => new AnimalTypeStat
                {
                    TypeName = g.Key ?? "Bilinmiyor",
                    Count = g.Count()
                })
                .ToListAsync();

            // 6. Yem Stokları Listesi
            viewModel.FeedStockList = await _context.FeedStocks
                .Select(f => new FeedStockStat
                {
                    Name = f.Name ?? "Bilinmeyen Yem",
                    Amount = f.Amount
                })
                .ToListAsync();

            // 7. Son Ürünler Listesi
            viewModel.ProductList = await _context.Products
                .OrderByDescending(p => p.ProductionDate)
                .Take(5)
                .ToListAsync();

            return View(viewModel);
        }

        // ==========================================
        // 2. EXCEL ÇIKTISI (EPPlus)
        // ==========================================
        public async Task<IActionResult> ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("FarmManagement");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Çiftlik Raporu");

                // Genel Bilgiler
                worksheet.Cells[1, 1].Value = "Çiftlik Genel Durum İstatistikleri";
                using (var titleRange = worksheet.Cells[1, 1, 1, 4])
                {
                    titleRange.Merge = true;
                    titleRange.Style.Font.Bold = true;
                    titleRange.Style.Font.Size = 14;
                }

                worksheet.Cells[3, 1].Value = "Toplam Hayvan";
                worksheet.Cells[3, 2].Value = await _context.Animals.CountAsync();

                worksheet.Cells[4, 1].Value = "Toplam Yem Stoğu";
                worksheet.Cells[4, 2].Value = await _context.FeedStocks.SumAsync(f => f.Amount);

                worksheet.Cells[5, 2].Value = await _context.Products.SumAsync(p => p.Quantity);

                // Yem Stok Detayları Tablosu
                worksheet.Cells[7, 1].Value = "Yem Stoğu Adı";
                worksheet.Cells[7, 2].Value = "Miktar";
                using (var headerRange = worksheet.Cells[7, 1, 7, 2])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
                }

                var feedStocks = await _context.FeedStocks.ToListAsync();
                int row = 8;
                foreach (var item in feedStocks)
                {
                    worksheet.Cells[row, 1].Value = item.Name;
                    worksheet.Cells[row, 2].Value = item.Amount;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Ciftlik_Durum_Raporu.xlsx");
            }
        }

        // ==========================================
        // 3. PDF ÇIKTISI (QuestPDF)
        // ==========================================
        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var totalAnimals = await _context.Animals.CountAsync();
            var totalFeed = await _context.FeedStocks.SumAsync(f => f.Amount);
            var totalProducts = await _context.Products.SumAsync(p => p.Quantity);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("ÇİFTLİK DURUM RAPORU")
                        .SemiBold().FontSize(22).FontColor(Colors.Green.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Genel Çiftlik İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Hayvan Sayısı: {totalAnimals}");
                            x.Item().Text($"Toplam Yem Stoğu Miktarı: {totalFeed}");
                            x.Item().Text($"Toplam Üretilen Ürün Miktarı: {totalProducts}");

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
                return File(stream.ToArray(), "application/pdf", "Ciftlik_Durum_Raporu.pdf");
            }
        }
    }
}
