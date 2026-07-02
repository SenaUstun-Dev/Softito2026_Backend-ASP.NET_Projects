using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SubscriptionSystemMvc.Models;

namespace SubscriptionSystemMvc.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string CustomerApiBase = "http://localhost:5081/api/customers";
        private const string SubscriptionApiBase = "http://localhost:5081/api/subscriptions";

        public ReportController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            var subscriptions = await client.GetFromJsonAsync<List<Subscription>>(SubscriptionApiBase) ?? new();

            var vm = new ReportViewModel
            {
                TotalCustomers = customers.Count,
                ActiveSubscriptions = subscriptions.Count(s => s.IsActive),
                TotalRevenue = subscriptions.Where(s => s.IsActive).Sum(s => s.Price),
                TypeDistribution = subscriptions
                    .GroupBy(s => s.SubscriptionType)
                    .Select(g => new TypeStatItem { TypeName = g.Key, Count = g.Count() })
                    .ToList()
            };

            return View(vm);
        }

        public async Task<IActionResult> ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("SubscriptionSystemMvc");

            var client = _httpClientFactory.CreateClient();
            var customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            var subscriptions = await client.GetFromJsonAsync<List<Subscription>>(SubscriptionApiBase) ?? new();

            using var package = new ExcelPackage();

            // Müşteriler sayfası
            var ws1 = package.Workbook.Worksheets.Add("Müşteriler");
            ws1.Cells[1, 1].Value = "ID";
            ws1.Cells[1, 2].Value = "Ad";
            ws1.Cells[1, 3].Value = "Soyad";
            ws1.Cells[1, 4].Value = "E-posta";
            ws1.Cells[1, 5].Value = "Telefon";
            ws1.Cells[1, 6].Value = "Aktif";
            for (int i = 0; i < customers.Count; i++)
            {
                var c = customers[i];
                ws1.Cells[i + 2, 1].Value = c.Id;
                ws1.Cells[i + 2, 2].Value = c.FirstName;
                ws1.Cells[i + 2, 3].Value = c.LastName;
                ws1.Cells[i + 2, 4].Value = c.Email;
                ws1.Cells[i + 2, 5].Value = c.PhoneNumber;
                ws1.Cells[i + 2, 6].Value = c.IsActive ? "Evet" : "Hayır";
            }
            ws1.Cells[ws1.Dimension.Address].AutoFitColumns();

            // Abonelikler sayfası
            var ws2 = package.Workbook.Worksheets.Add("Abonelikler");
            ws2.Cells[1, 1].Value = "ID";
            ws2.Cells[1, 2].Value = "Müşteri";
            ws2.Cells[1, 3].Value = "Tür";
            ws2.Cells[1, 4].Value = "Başlangıç";
            ws2.Cells[1, 5].Value = "Bitiş";
            ws2.Cells[1, 6].Value = "Ücret";
            ws2.Cells[1, 7].Value = "Aktif";
            for (int i = 0; i < subscriptions.Count; i++)
            {
                var s = subscriptions[i];
                ws2.Cells[i + 2, 1].Value = s.Id;
                ws2.Cells[i + 2, 2].Value = $"{s.CustomerFirstName} {s.CustomerLastName}";
                ws2.Cells[i + 2, 3].Value = s.SubscriptionType;
                ws2.Cells[i + 2, 4].Value = s.StartDate.ToString("dd.MM.yyyy");
                ws2.Cells[i + 2, 5].Value = s.EndDate.ToString("dd.MM.yyyy");
                ws2.Cells[i + 2, 6].Value = s.Price;
                ws2.Cells[i + 2, 7].Value = s.IsActive ? "Evet" : "Hayır";
            }
            ws2.Cells[ws2.Dimension.Address].AutoFitColumns();

            var bytes = package.GetAsByteArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SubscriptionRapor.xlsx");
        }

        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var client = _httpClientFactory.CreateClient();
            var customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            var subscriptions = await client.GetFromJsonAsync<List<Subscription>>(SubscriptionApiBase) ?? new();

            var totalRevenue = subscriptions.Where(s => s.IsActive).Sum(s => s.Price);
            var activeCount = subscriptions.Count(s => s.IsActive);

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Content().Column(col =>
                    {
                        col.Item().Text("Abonelik Sistemi - Rapor")
                            .FontSize(20).Bold().AlignCenter();

                        col.Item().PaddingVertical(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Toplam Müşteri: {customers.Count}").FontSize(12);
                            row.RelativeItem().Text($"Aktif Abonelik: {activeCount}").FontSize(12);
                            row.RelativeItem().Text($"Toplam Ciro: {totalRevenue:N2} TL").FontSize(12);
                        });

                        col.Item().PaddingTop(15).Text("Müşteriler").FontSize(14).Bold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(40);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(3);
                                cols.ConstantColumn(50);
                            });
                            table.Header(header =>
                            {
                                header.Cell().Background("#3b82f6").Text("ID").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Ad Soyad").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("E-posta").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Aktif").FontColor("#ffffff").Bold();
                            });
                            foreach (var c in customers)
                            {
                                table.Cell().BorderBottom(1).Text(c.Id.ToString());
                                table.Cell().BorderBottom(1).Text($"{c.FirstName} {c.LastName}");
                                table.Cell().BorderBottom(1).Text(c.Email);
                                table.Cell().BorderBottom(1).Text(c.IsActive ? "Evet" : "Hayır");
                            }
                        });

                        col.Item().PaddingTop(20).Text("Abonelikler").FontSize(14).Bold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(40);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(1);
                                cols.ConstantColumn(50);
                            });
                            table.Header(header =>
                            {
                                header.Cell().Background("#3b82f6").Text("ID").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Müşteri").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Tür").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Ücret").FontColor("#ffffff").Bold();
                                header.Cell().Background("#3b82f6").Text("Aktif").FontColor("#ffffff").Bold();
                            });
                            foreach (var s in subscriptions)
                            {
                                table.Cell().BorderBottom(1).Text(s.Id.ToString());
                                table.Cell().BorderBottom(1).Text($"{s.CustomerFirstName} {s.CustomerLastName}");
                                table.Cell().BorderBottom(1).Text(s.SubscriptionType);
                                table.Cell().BorderBottom(1).Text($"{s.Price:N2} TL");
                                table.Cell().BorderBottom(1).Text(s.IsActive ? "Evet" : "Hayır");
                            }
                        });
                    });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", "SubscriptionRapor.pdf");
        }
    }
}
