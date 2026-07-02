using Dapper;
using Dapper_MagicShop.Context;
using Dapper_MagicShop.Helpers;
using Dapper_MagicShop.Models;
using Dapper_MagicShop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Dapper_MagicShop.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class AdminController : Controller
    {
        private readonly MagicShopDbContext _context;

        public AdminController(MagicShopDbContext context)
        {
            _context = context;
        }

        // 1. Admin Index Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // 2. Students List
        public async Task<IActionResult> Students()
        {
            var students = await _context.ListelemeAsync<Student>("sp_GetAllStudents");
            return View(students);
        }

        // 3. Create Student (GET)
        [HttpGet]
        public async Task<IActionResult> CreateStudent()
        {
            ViewBag.Ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View(new RegisterViewModel { Role = "Student" });
        }

        // 3. Create Student (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(RegisterViewModel model, int? atelierId, int? mentorId)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
                ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
                return View(model);
            }

            string hashedPw = PasswordHasher.HashPassword(model.Password);

            // Önce kullanıcıyı kaydet
            var parameters = new DynamicParameters();
            parameters.Add("FirstName", model.FirstName);
            parameters.Add("LastName", model.LastName);
            parameters.Add("Email", model.Email);
            parameters.Add("PasswordHash", hashedPw);
            parameters.Add("Role", "Student");

            await _context.ExecuteReturnAsync("sp_RegisterWitch", parameters);

            // Kaydedilen bu öğrencinin ID'sini e-postadan bul
            var getParam = new DynamicParameters();
            getParam.Add("Email", model.Email);
            var witchList = await _context.ListelemeAsync<Student>("sp_GetWitchByEmail", getParam);
            var student = witchList.FirstOrDefault();

            if (student != null)
            {
                // Atelier ataması yap
                if (atelierId.HasValue)
                {
                    var atelierParams = new DynamicParameters();
                    atelierParams.Add("WitchId", student.Id);
                    atelierParams.Add("AtelierId", atelierId.Value);
                    await _context.ExecuteReturnAsync("sp_AssignWitchToAtelier", atelierParams);
                }

                // Mentor ataması yap
                if (mentorId.HasValue)
                {
                    var mentorParams = new DynamicParameters();
                    mentorParams.Add("StudentId", student.Id);
                    mentorParams.Add("MentorId", mentorId.Value);
                    await _context.ExecuteReturnAsync("sp_AssignMentor", mentorParams);
                }
            }

            return RedirectToAction(nameof(Students));
        }

        // 4. Edit Student (GET)
        [HttpGet]
        public async Task<IActionResult> EditStudent(int id)
        {
            // Öğrencileri çek ve filtrele
            var students = await _context.ListelemeAsync<Student>("sp_GetAllStudents");
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.Ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View(student);
        }

        // 4. Edit Student (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStudent(Student model)
        {
            // Model validasyonunda gereksiz alanları kaldır
            ModelState.Remove("PasswordHash");
            ModelState.Remove("Role");

            if (!ModelState.IsValid)
            {
                ViewBag.Ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
                ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
                return View(model);
            }

            var parameters = new DynamicParameters();
            parameters.Add("Id", model.Id);
            parameters.Add("FirstName", model.FirstName);
            parameters.Add("LastName", model.LastName);
            parameters.Add("Email", model.Email);
            parameters.Add("AtelierId", model.AtelierId);
            parameters.Add("MentorId", model.MentorId);

            await _context.ExecuteReturnAsync("sp_UpdateStudent", parameters);
            return RedirectToAction(nameof(Students));
        }

        // 5. Delete Student (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Id", id);

            await _context.ExecuteReturnAsync("sp_DeleteWitch", parameters);
            return RedirectToAction(nameof(Students));
        }

        // 6. Reports Panel
        public async Task<IActionResult> Reports()
        {
            var viewModel = new AdminReportViewModel
            {
                AtelierAverages = await _context.ListelemeAsync<AtelierReportRow>("sp_Report_AtelierAverages"),
                ForbiddenSpells = await _context.ListelemeAsync<ForbiddenSpellsReportRow>("sp_Report_ForbiddenSpellsByTeacher"),
                MentorApprentices = await _context.ListelemeAsync<MentorReportRow>("sp_Report_MentorApprenticeCounts"),
                SpellIntensity = await _context.ListelemeAsync<SpellIntensityReportRow>("sp_Report_SpellIntensityAnalysis"),
                InactiveWitches = await _context.ListelemeAsync<InactiveWitchReportRow>("sp_Report_InactiveWitches")
            };

            return View(viewModel);
        }

        public async Task<IActionResult> ExportExcel()
        {
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("Dapper_MagicShop");

            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Atölye Raporu");

                worksheet.Cells[1, 1].Value = "Atölye Adı";
                worksheet.Cells[1, 2].Value = "Lokasyon";
                worksheet.Cells[1, 3].Value = "Öğrenci Sayısı";
                worksheet.Cells[1, 4].Value = "Büyü Sayısı";

                using (var headerRange = worksheet.Cells[1, 1, 1, 4])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSkyBlue);
                }

                var atelierData = await _context.ListelemeAsync<AtelierReportRow>("sp_Report_AtelierAverages");

                int row = 2;
                foreach (var item in atelierData)
                {
                    worksheet.Cells[row, 1].Value = item.AtelierName;
                    worksheet.Cells[row, 2].Value = item.Location;
                    worksheet.Cells[row, 3].Value = item.ApprenticeCount;
                    worksheet.Cells[row, 4].Value = item.TotalSpellsDiscovered;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Atolye_Raporu.xlsx");
            }
        }

        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var atelierData = await _context.ListelemeAsync<AtelierReportRow>("sp_Report_AtelierAverages");

            int totalAteliers = atelierData.Count();
            int totalApprentices = atelierData.Sum(a => a.ApprenticeCount);
            int totalSpellsDiscovered = atelierData.Sum(a => a.TotalSpellsDiscovered);

            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("SİHİR OKULU GENEL DURUM RAPORU")
                        .SemiBold().FontSize(22).FontColor(QuestPDF.Helpers.Colors.Indigo.Medium);

                    page.Content()
                        .PaddingVertical(1, QuestPDF.Infrastructure.Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Akademi Özet İstatistikleri").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Atölye Sayısı: {totalAteliers}");
                            x.Item().Text($"Kayıtlı Çırak (Öğrenci) Sayısı: {totalApprentices}");
                            x.Item().Text($"Toplam Keşfedilen Büyü Sayısı: {totalSpellsDiscovered}");

                            x.Item().PaddingTop(20).Text("Bu rapor Dapper ve QuestPDF kullanılarak otomatik üretilmiştir.").Italic();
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

            using (var stream = new System.IO.MemoryStream())
            {
                document.GeneratePdf(stream);
                return File(stream.ToArray(), "application/pdf", "Sihir_Okulu_Raporu.pdf");
            }
        }
    }
}
