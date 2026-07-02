using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StreamGamePlatform.Data.Repository;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class StoreController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public StoreController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _context = context;
        }

        // Satın Alma İşlemi - Transaction yönetimi ile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Purchase(int gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var game = _unitOfWork.Game.GetFirstOrDefault(g => g.Id == gameId);
            if (game == null)
            {
                TempData["error"] = "Oyun bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Kullanıcının bu oyuna zaten sahip olup olmadığını kontrol et
            var existingLibrary = _unitOfWork.Library.GetFirstOrDefault(
                l => l.UserId == user.Id && l.GameId == gameId);
            if (existingLibrary != null)
            {
                TempData["error"] = "Bu oyun zaten kütüphanenizde bulunuyor.";
                return RedirectToAction("Detail", "Home", new { id = gameId });
            }

            // Bakiye kontrolü
            if (user.WalletBalance < game.Price)
            {
                TempData["error"] = "Yetersiz bakiye! Lütfen cüzdanınıza bakiye yükleyin.";
                return RedirectToAction("Detail", "Home", new { id = gameId });
            }

            // *** TRANSACTION YÖNETİMİ ***
            // Unit Of Work ile 3 ayrı tablo güncelleniyor:
            // 1. Kullanıcı bakiyesi düşürülür
            // 2. PurchaseTransaction kaydı oluşturulur
            // 3. Library'ye oyun eklenir
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Bakiye düşür
                user.WalletBalance -= game.Price;
                await _userManager.UpdateAsync(user);

                // 2. Satın alma kaydı (fatura)
                var purchaseTransaction = new PurchaseTransaction
                {
                    UserId = user.Id,
                    GameId = gameId,
                    PricePaid = game.Price,
                    PurchaseDate = DateTime.Now,
                    PaymentMethod = "Cüzdan Bakiyesi",
                    TransactionStatus = "Success"
                };
                _unitOfWork.PurchaseTransaction.Add(purchaseTransaction);

                // 3. Kütüphaneye ekle
                var library = new Library
                {
                    UserId = user.Id,
                    GameId = gameId,
                    AcquiredDate = DateTime.Now,
                    PlayTimeHours = 0
                };
                _unitOfWork.Library.Add(library);

                _unitOfWork.Save();
                await transaction.CommitAsync();

                TempData["success"] = $"'{game.Title}' başarıyla satın alındı!";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["error"] = "Satın alma işlemi sırasında bir hata oluştu. İşlem geri alındı.";
            }

            return RedirectToAction("Index", "Library");
        }
    }
}
