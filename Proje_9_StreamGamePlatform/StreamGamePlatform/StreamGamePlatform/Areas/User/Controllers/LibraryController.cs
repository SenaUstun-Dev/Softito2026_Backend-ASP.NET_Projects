using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class LibraryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public LibraryController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? searchTerm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var libraryList = _unitOfWork.Library.GetAll(
                l => l.UserId == user.Id,
                includeProperties: "Game,Game.Category");

            // Kütüphanede arama
            if (!string.IsNullOrEmpty(searchTerm))
            {
                libraryList = libraryList.Where(l =>
                    l.Game.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                ViewBag.SearchTerm = searchTerm;
            }

            return View(libraryList);
        }

        // Oynama simülasyonu - oynama süresini artır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Play(int libraryId, double hours = 1.0)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var libraryItem = _unitOfWork.Library.GetFirstOrDefault(
                l => l.Id == libraryId && l.UserId == user.Id);

            if (libraryItem == null)
            {
                TempData["error"] = "Kütüphane kaydı bulunamadı.";
                return RedirectToAction("Index");
            }

            libraryItem.PlayTimeHours += hours;
            _unitOfWork.Library.Update(libraryItem);
            _unitOfWork.Save();

            TempData["success"] = $"{hours} saat oynadınız!";
            return RedirectToAction("Index");
        }
    }
}
