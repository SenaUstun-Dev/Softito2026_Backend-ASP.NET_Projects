using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeGiysem.Data;
using NeGiysem.Models;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace NeGiysem.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new ReportViewModel();

            // 1. Temel Sayımlar
            model.TotalClothings = await _context.Clothings.CountAsync();
            model.TotalWardrobes = await _context.Wardrobes.CountAsync();
            model.TotalUsers = await _context.Users.CountAsync();

            // 2. Kıyafet Tür Dağılımı
            model.TypeDistribution = await _context.Clothings
                .Where(c => c.Type != null && c.Type != "")
                .GroupBy(c => c.Type)
                .Select(g => new StatItem
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // 3. Kıyafet Renk Dağılımı
            model.ColorDistribution = await _context.Clothings
                .Where(c => c.Color != null && c.Color != "")
                .GroupBy(c => c.Color)
                .Select(g => new StatItem
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("NeGiysem");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Gardırop Raporu");

                // Tablo Başlıkları
                worksheet.Cells[1, 1].Value = "Kıyafet Adı";
                worksheet.Cells[1, 2].Value = "Tür";
                worksheet.Cells[1, 3].Value = "Renk";
                worksheet.Cells[1, 4].Value = "Boy / Kesim";

                using (var headerRange = worksheet.Cells[1, 1, 1, 4])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightPink);
                }

                var clothings = await _context.Clothings.ToListAsync();

                int row = 2;
                foreach (var item in clothings)
                {
                    worksheet.Cells[row, 1].Value = item.Name;
                    worksheet.Cells[row, 2].Value = item.Type;
                    worksheet.Cells[row, 3].Value = item.Color;
                    worksheet.Cells[row, 4].Value = item.Length;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Gardiroptaki_Kiyafetler_Raporu.xlsx");
            }
        }

        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var totalClothings = await _context.Clothings.CountAsync();
            var totalWardrobes = await _context.Wardrobes.CountAsync();
            var totalUsers = await _context.Users.CountAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("NE GİYSEM? GARDIROP YÖNETİM RAPORU")
                        .SemiBold().FontSize(20).FontColor(Colors.Pink.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Gardırop İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Tanımlı Kullanıcı: {totalUsers}");
                            x.Item().Text($"Toplam Gardırop Sayısı: {totalWardrobes}");
                            x.Item().Text($"Toplam Kayıtlı Kıyafet Sayısı: {totalClothings}");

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
                return File(stream.ToArray(), "application/pdf", "Gardirop_Durum_Raporu.pdf");
            }
        }
    }
}
