using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Data.SqlClient;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace RazorPagePractice.Pages
{
    public class RaporlarModel : PageModel
    {
        public int TotalFilms { get; set; }
        public int TotalActors { get; set; }
        public int TotalDirectors { get; set; }

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage("/Account/Login");
            }

            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // 1. Toplam Film Sayısı
                string sqlFilms = "SELECT COUNT(*) FROM Filmler";
                using (SqlCommand cmd = new SqlCommand(sqlFilms, connection))
                {
                    TotalFilms = (int)cmd.ExecuteScalar();
                }

                // 2. Toplam Oyuncu Sayısı
                string sqlActors = "SELECT COUNT(*) FROM Oyuncular";
                using (SqlCommand cmd = new SqlCommand(sqlActors, connection))
                {
                    TotalActors = (int)cmd.ExecuteScalar();
                }

                // 3. Toplam Yönetmen Sayısı
                string sqlDirectors = "SELECT COUNT(*) FROM Yonetmenler";
                using (SqlCommand cmd = new SqlCommand(sqlDirectors, connection))
                {
                    TotalDirectors = (int)cmd.ExecuteScalar();
                }
            }

            return Page();
        }

        public IActionResult OnGetExportExcel()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage("/Account/Login");
            }

            ExcelPackage.License.SetNonCommercialPersonal("RazorPagePractice");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Filmler");

                worksheet.Cells[1, 1].Value = "Film Adı";
                worksheet.Cells[1, 2].Value = "Tür";
                worksheet.Cells[1, 3].Value = "Yıl";

                using (var headerRange = worksheet.Cells[1, 1, 1, 3])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                }

                string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT FilmAdi, Tur, Yil FROM Filmler";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int row = 2;
                        while (reader.Read())
                        {
                            worksheet.Cells[row, 1].Value = reader.GetString(0);
                            worksheet.Cells[row, 2].Value = reader.GetString(1);
                            worksheet.Cells[row, 3].Value = reader.GetInt32(2);
                            row++;
                        }
                    }
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Filmler_Raporu.xlsx");
            }
        }

        public IActionResult OnGetExportPdf()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage("/Account/Login");
            }

            QuestPDF.Settings.License = LicenseType.Community;

            int films = 0;
            int actors = 0;
            int directors = 0;

            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                films = (int)new SqlCommand("SELECT COUNT(*) FROM Filmler", connection).ExecuteScalar();
                actors = (int)new SqlCommand("SELECT COUNT(*) FROM Oyuncular", connection).ExecuteScalar();
                directors = (int)new SqlCommand("SELECT COUNT(*) FROM Yonetmenler", connection).ExecuteScalar();
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("FİLM KÜTÜPHANESİ RAPORU")
                        .SemiBold().FontSize(22).FontColor(Colors.Red.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Genel Kütüphane İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Kayıtlı Film: {films}");
                            x.Item().Text($"Toplam Kayıtlı Oyuncu: {actors}");
                            x.Item().Text($"Toplam Kayıtlı Yönetmen: {directors}");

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
                return File(stream.ToArray(), "application/pdf", "Film_Kutuphanesi_Raporu.pdf");
            }
        }
    }
}
