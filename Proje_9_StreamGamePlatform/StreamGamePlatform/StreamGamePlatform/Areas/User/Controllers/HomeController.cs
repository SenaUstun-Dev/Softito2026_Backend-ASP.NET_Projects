using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public IActionResult Index(string? searchTerm, int? categoryId, int page = 1)
        {
            int pageSize = 6;
            var gameList = _unitOfWork.Game.GetAll(g => g.IsActive, includeProperties: "Category");

            // Arama (Search)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                gameList = gameList.Where(g =>
                    g.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (g.Developer != null && g.Developer.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (g.Publisher != null && g.Publisher.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
                ViewBag.SearchTerm = searchTerm;
            }

            // Kategori filtreleme (Combobox)
            if (categoryId != null && categoryId > 0)
            {
                gameList = gameList.Where(g => g.CategoryId == categoryId);
                ViewBag.SelectedCategory = categoryId;
            }

            // Kategori listesi - filtreleme için
            ViewBag.Categories = _unitOfWork.Category.GetAll();

            // Pagination
            var totalItems = gameList.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var pagedGames = gameList.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(pagedGames);
        }

        public IActionResult Detail(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var game = _unitOfWork.Game.GetFirstOrDefault(g => g.Id == id, includeProperties: "Category");
            if (game == null)
            {
                return NotFound();
            }

            // Oyuna ait yorumlar
            var reviews = _unitOfWork.GameReview.GetAll(r => r.GameId == id, includeProperties: "User");
            ViewBag.Reviews = reviews;

            // Ortalama puan
            if (reviews.Any())
            {
                ViewBag.AverageRating = reviews.Average(r => r.Rating);
            }
            else
            {
                ViewBag.AverageRating = 0;
            }

            // Kullanıcı bu oyuna sahip mi kontrolü
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                var ownsGame = _unitOfWork.Library.GetFirstOrDefault(l => l.UserId == userId && l.GameId == id) != null;
                ViewBag.UserOwnsGame = ownsGame;
                ViewData["GameId"] = id;
            }
            else
            {
                ViewBag.UserOwnsGame = false;
            }

            return View(game);
        }
    }
}
