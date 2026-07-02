using Microsoft.AspNetCore.Mvc;
using OnlineLectureManagement.Data;
using OnlineLectureManagement.Model.ViewModels;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authorization;

namespace OnlineLectureManagement.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ExportExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("OnlineLectureManagement");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Yaklaşan Dersler");

                worksheet.Cells[1, 1].Value = "Ders Adı";
                worksheet.Cells[1, 2].Value = "Ders Tarihi";

                using (var headerRange = worksheet.Cells[1, 1, 1, 2])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSkyBlue);
                }

                var lessons = _context.Lessons
                    .Where(x => x.LessonDate >= DateTime.Today)
                    .OrderBy(x => x.LessonDate)
                    .ToList();

                int row = 2;
                foreach (var lesson in lessons)
                {
                    worksheet.Cells[row, 1].Value = lesson.LessonName;
                    worksheet.Cells[row, 2].Value = lesson.LessonDate.ToString("dd.MM.yyyy HH:mm");
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Yaklasan_Dersler_Raporu.xlsx");
            }
        }

        public IActionResult ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var totalUsers = _context.Users.Count();
            var totalPrograms = _context.Programs.Count();
            var totalLessons = _context.Lessons.Count();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text("ONLINE DERS YÖNETİM SİSTEMİ RAPORU")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(15);

                            x.Item().Text("Genel İstatistikler").FontSize(14).SemiBold();
                            x.Item().Text($"Toplam Kayıtlı Öğrenci/Kullanıcı: {totalUsers}");
                            x.Item().Text($"Toplam Eğitim Programı: {totalPrograms}");
                            x.Item().Text($"Toplam Ders Sayısı: {totalLessons}");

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
                return File(stream.ToArray(), "application/pdf", "Ders_Sistemi_Durum_Raporu.pdf");
            }
        }

        // JOIN 1
        public IActionResult StudentPrograms()
        {
            var result =
                from u in _context.Users
                    // 1. Sol Join: ProgramUsers tablosu için
                join pu in _context.ProgramUsers on u.UserId equals pu.UserId into userPrograms
                from up in userPrograms.DefaultIfEmpty()

                    // 2. Sol Join: Programs tablosu için
                join p in _context.Programs on up.ProgramId equals p.ProgramId into progs
                from pr in progs.DefaultIfEmpty()

                select new StudentProgramVM
                {
                    UserName = u.FullName,
                    // Eğer pr null ise (programı yoksa) "Program Atanmadı" yazdırıyoruz
                    ProgramName = pr != null ? pr.ProgramName : "Program Atanmadı"
                };

            return View(result.ToList());
        }

        // JOIN 2
        public IActionResult ProgramLessons()
        {
            var result =
                from p in _context.Programs
                join l in _context.Lessons
                    on p.ProgramId equals l.ProgramId
                select new ProgramLessonVM
                {
                    ProgramName = p.ProgramName,
                    LessonName = l.LessonName,
                    LessonDate = l.LessonDate
                };

            return View(result.ToList());
        }

        // JOIN 3
        public IActionResult LessonStudents()
        {
            var result =
                from l in _context.Lessons
                join p in _context.Programs
                    on l.ProgramId equals p.ProgramId
                join pu in _context.ProgramUsers
                    on p.ProgramId equals pu.ProgramId
                join u in _context.Users
                    on pu.UserId equals u.UserId
                select new LessonStudentVM
                {
                    LessonName = l.LessonName,
                    ProgramName = p.ProgramName,
                    StudentName = u.FullName
                };

            return View(result.ToList());
        }

        // GROUP BY
        public IActionResult ProgramStudentCounts()
        {
            var result =
                from pu in _context.ProgramUsers
                group pu by pu.CourseProgram != null ? pu.CourseProgram.ProgramName : "Bilinmeyen Program" into g
                select new ProgramStudentCountVM
                {
                    ProgramName = g.Key,
                    StudentCount = g.Count()
                };

            return View(result.ToList());
        }

        // Normal Query
        public IActionResult UpcomingLessons()
        {
            var result =
                _context.Lessons
                .Where(x => x.LessonDate >= DateTime.Today)
                .Select(x => new UpcomingLessonVM
                {
                    LessonName = x.LessonName,
                    LessonDate = x.LessonDate
                })
                .OrderBy(x => x.LessonDate)
                .ToList();

            return View(result);
        }
    }
}