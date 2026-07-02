using BorrowBookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace BorrowBookManager.Controllers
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

            // 1. Toplam Kitap
            model.TotalBooks = await _context.Books.CountAsync();

            // 2. Toplam Yazar
            model.TotalAuthors = await _context.Authors.CountAsync();

            // 3. Toplam Ödünç Verilen
            model.TotalActiveLoans = await _context.Borrowers.CountAsync();

            // 4. Yazar Başına Ortalama Kitap Sayısı
            if (model.TotalAuthors > 0)
            {
                model.AverageBooksPerAuthor = Math.Round((double)model.TotalBooks / model.TotalAuthors, 1);
            }
            else
            {
                model.AverageBooksPerAuthor = 0;
            }

            // 5. En Çok Kitabı Olan İlk 3 Yazar
            model.TopAuthors = await _context.Authors
                .Select(a => new StatPair
                {
                    Name = a.Name,
                    Count = a.Books != null ? a.Books.Count() : 0
                })
                .OrderByDescending(x => x.Count)
                .Take(3)
                .ToListAsync();

            // 6. 10 Günden Uzun Süredir Teslim Edilmeyen Borrow Kayıtları (Şu anki tarihe göre)
            var tenDaysAgo = DateTime.Now.AddDays(-10);
            var overdueItems = await _context.Borrowers
                .Include(br => br.Book)
                .Where(br => br.BorrowDate < tenDaysAgo)
                .ToListAsync();

            model.OverdueLoans = overdueItems
                .Select(br => new OverdueLoanItem
                {
                    BorrowerName = br.FullName,
                    BookTitle = br.Book != null ? br.Book.Title : "Bilinmiyor",
                    DaysElapsed = (DateTime.Now - br.BorrowDate).Days
                })
                .OrderByDescending(x => x.DaysElapsed)
                .ToList();

            // 7. En Popüler Kitaplar
            model.TopBorrowedBooks = await _context.Borrowers
                .Include(br => br.Book)
                .GroupBy(br => br.Book != null ? br.Book.Title : "Bilinmeyen Kitap")
                .Select(g => new StatPair
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(3)
                .ToListAsync();

            // 8. Yazarların Ülke Dağılımı
            model.CountryDistribution = await _context.Authors
                .Where(a => a.Country != null && a.Country != "")
                .GroupBy(a => a.Country)
                .Select(g => new StatPair
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // 9. Son Ödünç Alınan 5 Kayıt (Kronolojik Akış)
            model.RecentLoans = await _context.Borrowers
                .Include(br => br.Book)
                .OrderByDescending(br => br.BorrowDate)
                .Take(5)
                .Select(br => new RecentActivityItem
                {
                    BorrowerName = br.FullName,
                    BookTitle = br.Book != null ? br.Book.Title : "Bilinmiyor",
                    BorrowDate = br.BorrowDate
                })
                .ToListAsync();

            // 10. En Çok Kitap Ödünç Alan Ziyaretçi
            model.MostActiveBorrower = await _context.Borrowers
                .GroupBy(br => br.FullName)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync() ?? "Hiç kimse";

            return View(model);
        }

        // EPPlus ile Excel çıktısı
        public async Task<IActionResult> ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("BorrowBookManager");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Popüler Kitaplar");

                // Tablo Başlıkları
                worksheet.Cells[1, 1].Value = "Kitap Adı";
                worksheet.Cells[1, 2].Value = "Ödünç Alınma Sayısı";

                using (var headerRange = worksheet.Cells[1, 1, 1, 2])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                var topBorrowedBooks = await _context.Borrowers
                    .Include(br => br.Book)
                    .GroupBy(br => br.Book != null ? br.Book.Title : "Bilinmeyen Kitap")
                    .Select(g => new StatPair
                    {
                        Name = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync();

                int row = 2;
                foreach (var item in topBorrowedBooks)
                {
                    worksheet.Cells[row, 1].Value = item.Name;
                    worksheet.Cells[row, 2].Value = item.Count;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Kitap_Odunc_Raporu.xlsx");
            }
        }

        // QuestPDF ile PDF çıktısı
        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var totalBooks = await _context.Books.CountAsync();
            var totalAuthors = await _context.Authors.CountAsync();
            var totalActiveLoans = await _context.Borrowers.CountAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("KİTAP ÖDÜNÇ YÖNETİM RAPORU")
                        .SemiBold().FontSize(22).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Genel İstatistikler").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Kitap Sayısı: {totalBooks}");
                            x.Item().Text($"Toplam Yazar Sayısı: {totalAuthors}");
                            x.Item().Text($"Toplam Ödünç İşlemi: {totalActiveLoans}");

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
                return File(stream.ToArray(), "application/pdf", "Kitap_Odunc_Raporu.pdf");
            }
        }
    }
}