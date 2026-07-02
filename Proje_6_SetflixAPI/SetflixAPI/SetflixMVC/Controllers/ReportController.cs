using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SetflixMVC.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using System;

namespace SetflixMVC.Controllers
{
    [Authorize] // Sadece giriş yapmış kullanıcılar erişebilir
    public class ReportController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7138/api/Movies";

        private async Task<List<Movie>> GetMoviesFromApi()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync($"{_apiUrl}/GetMovies");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Movie>>(content) ?? new List<Movie>();
                }
            }
            return new List<Movie>();
        }

        public async Task<IActionResult> Index()
        {
            var movies = await GetMoviesFromApi();
            var model = new ReportViewModel();

            if (movies.Any())
            {
                model.TotalMovies = movies.Count;
                model.AverageImdbRating = Math.Round(movies.Average(m => m.ImdbRating), 1);
                model.TotalDurationMinutes = movies.Sum(m => m.DurationMinutes);

                model.GenreDistribution = movies
                    .GroupBy(m => m.Genre)
                    .Select(g => new GenreStatItem
                    {
                        Genre = g.Key ?? "Belirtilmemiş",
                        Count = g.Count()
                    })
                    .ToList();
            }

            return View(model);
        }

        public async Task<IActionResult> ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Setflix");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Filmler");

                worksheet.Cells[1, 1].Value = "Film Adı";
                worksheet.Cells[1, 2].Value = "Tür";
                worksheet.Cells[1, 3].Value = "Süre (Dakika)";
                worksheet.Cells[1, 4].Value = "IMDb Puanı";

                using (var headerRange = worksheet.Cells[1, 1, 1, 4])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSkyBlue);
                }

                var movies = await GetMoviesFromApi();

                int row = 2;
                foreach (var item in movies)
                {
                    worksheet.Cells[row, 1].Value = item.Title;
                    worksheet.Cells[row, 2].Value = item.Genre;
                    worksheet.Cells[row, 3].Value = item.DurationMinutes;
                    worksheet.Cells[row, 4].Value = item.ImdbRating;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Setflix_Filmler_Raporu.xlsx");
            }
        }

        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var movies = await GetMoviesFromApi();
            int total = movies.Count;
            double avgRating = total > 0 ? Math.Round(movies.Average(m => m.ImdbRating), 1) : 0;
            int totalDuration = movies.Sum(m => m.DurationMinutes);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("SETFLIX KÜTÜPHANE RAPORU")
                        .SemiBold().FontSize(22).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Kütüphane Özet İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Film Sayısı: {total}");
                            x.Item().Text($"Ortalama IMDb Puanı: {avgRating}");
                            x.Item().Text($"Toplam İzleme Süresi: {totalDuration} dakika");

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
                return File(stream.ToArray(), "application/pdf", "Setflix_Kutuphane_Raporu.pdf");
            }
        }
    }
}
