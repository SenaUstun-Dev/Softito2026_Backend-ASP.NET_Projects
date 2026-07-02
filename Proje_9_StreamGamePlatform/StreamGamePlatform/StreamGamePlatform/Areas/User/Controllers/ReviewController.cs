using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameReview review)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Kullanıcının bu oyunu kütüphanesinde olup olmadığını kontrol et
            var hasGame = _unitOfWork.Library.GetFirstOrDefault(
                l => l.UserId == user.Id && l.GameId == review.GameId);

            if (hasGame == null)
            {
                TempData["error"] = "Yorum yapabilmek için oyuna sahip olmalısınız.";
                return RedirectToAction("Detail", "Home", new { id = review.GameId });
            }

            // Daha önce yorum yapılmış mı kontrolü
            var existingReview = _unitOfWork.GameReview.GetFirstOrDefault(
                r => r.UserId == user.Id && r.GameId == review.GameId);

            if (existingReview != null)
            {
                TempData["error"] = "Bu oyuna zaten yorum yapmışsınız.";
                return RedirectToAction("Detail", "Home", new { id = review.GameId });
            }

            review.UserId = user.Id;
            review.ReviewDate = DateTime.Now;

            _unitOfWork.GameReview.Add(review);
            _unitOfWork.Save();

            TempData["success"] = "Yorumunuz başarıyla eklendi.";
            return RedirectToAction("Detail", "Home", new { id = review.GameId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var review = _unitOfWork.GameReview.GetFirstOrDefault(
                r => r.Id == id && r.UserId == user.Id);

            if (review == null)
            {
                TempData["error"] = "Yorum bulunamadı.";
                return RedirectToAction("Detail", "Home", new { id = gameId });
            }

            _unitOfWork.GameReview.Remove(review);
            _unitOfWork.Save();

            TempData["success"] = "Yorumunuz silindi.";
            return RedirectToAction("Detail", "Home", new { id = gameId });
        }
    }
}
