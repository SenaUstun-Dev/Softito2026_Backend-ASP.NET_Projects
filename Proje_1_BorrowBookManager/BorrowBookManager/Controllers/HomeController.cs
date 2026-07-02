using BorrowBookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BorrowBookManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Dependency Injection ile DB context'i içeri alıyoruz (Aynı diğer controller'lardaki gibi)
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Ana sayfadaki form burayı tetikleyecek
        [HttpGet]
        public async Task<IActionResult> Search(string? bookTitle, string? authorName, string? borrowerName)
        {
            // İpucu: Java'daki Stream API mantığı gibi bir IQueryable sorgu zinciri başlatıyoruz.
            // Veritabanına henüz gitmedi, sorguyu parça parça inşa edeceğiz.
            var booksQuery = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            // 1. Kriter: Kitap ismi yazılmışsa filtrele (SQL: WHERE Title LIKE '%...%')
            if (!string.IsNullOrWhiteSpace(bookTitle))
            {
                booksQuery = booksQuery.Where(b => b.Title.Contains(bookTitle));
            }

            // 2. Kriter: Yazar ismi yazılmışsa filtrele (SQL JOIN üzerinden filtreleme)
            if (!string.IsNullOrWhiteSpace(authorName))
            {
                booksQuery = booksQuery.Where(b => b.Author.Name.Contains(authorName));
            }

            // Verileri belleğe (RAM) çekiyoruz
            var filteredBooks = await booksQuery.ToListAsync();

            // 3. Kriter: Eğer Admin switch'i açılmış ve borrowerName girilmişse
            // Ayrı bir sorguyla ödünç alanları bulup ViewBag ile sayfaya fırlatacağız.
            if (!string.IsNullOrWhiteSpace(borrowerName))
            {
                var borrowers = await _context.Borrowers
                    .Include(b => b.Book)
                    .Where(b => b.FullName.Contains(borrowerName))
                    .ToListAsync();

                ViewBag.BorrowerResults = borrowers;
                ViewBag.SearchBorrowerName = borrowerName; // Ekrandaki başlıkta ne arandığını göstermek için
            }

            // Input'lara yazılan değerleri geri gönderiyoruz ki sayfa yenilenince kutuların içi boşalmasın
            ViewBag.SearchBookTitle = bookTitle;
            ViewBag.SearchAuthorName = authorName;

            return View(filteredBooks);
        }
    }
}