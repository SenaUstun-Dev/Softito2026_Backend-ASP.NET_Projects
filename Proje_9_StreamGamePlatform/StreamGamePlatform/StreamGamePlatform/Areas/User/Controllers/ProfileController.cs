using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;

namespace StreamGamePlatform.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProfileController(UserManager<ApplicationUser> userManager, IWebHostEnvironment hostEnvironment)
        {
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            return View(user);
        }

        // Cüzdana para yükleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBalance(double amount)
        {
            if (amount <= 0)
            {
                TempData["error"] = "Geçerli bir tutar giriniz.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            user.WalletBalance += amount;
            await _userManager.UpdateAsync(user);

            TempData["success"] = $"{amount:C} başarıyla cüzdanınıza yüklendi.";
            return RedirectToAction("Index");
        }

        // Profil resmi yükleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfilePicture(IFormFile? file)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            if (file != null)
            {
                string wwwRootPath = _hostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString();
                var uploadRoot = Path.Combine(wwwRootPath, @"img/profiles");
                var extension = Path.GetExtension(file.FileName);

                if (!Directory.Exists(uploadRoot))
                {
                    Directory.CreateDirectory(uploadRoot);
                }

                // Eski profil resmini sil
                if (user.ProfilePicture != null)
                {
                    var oldPicPath = Path.Combine(wwwRootPath, user.ProfilePicture.TrimStart('/'));
                    if (System.IO.File.Exists(oldPicPath))
                    {
                        System.IO.File.Delete(oldPicPath);
                    }
                }

                using (var fileStream = new FileStream(Path.Combine(uploadRoot, fileName + extension), FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                user.ProfilePicture = @"/img/profiles/" + fileName + extension;
                await _userManager.UpdateAsync(user);

                TempData["success"] = "Profil fotoğrafınız güncellendi.";
            }

            return RedirectToAction("Index");
        }
    }
}
