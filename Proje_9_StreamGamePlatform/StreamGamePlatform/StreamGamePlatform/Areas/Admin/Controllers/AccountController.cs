using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StreamGamePlatform.Model;
using StreamGamePlatform.Model.ViewModels;

namespace StreamGamePlatform.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // GET: /Admin/Account/Login
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }
            return View();
        }

        // POST: /Admin/Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        var roles = await _userManager.GetRolesAsync(user!);
                        if (roles.Contains("Admin"))
                        {
                            TempData["success"] = "Yönetici girişi başarılı!";
                            return RedirectToAction("Index", "Home", new { area = "Admin" });
                        }
                        else
                        {
                            // Admin rolü yoksa oturumu kapat ve hata ver
                            await _signInManager.SignOutAsync();
                            ModelState.AddModelError("", "Erişim Engellendi: Yönetici yetkiniz bulunmamaktadır.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Geçersiz e-posta veya şifre.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Geçersiz e-posta veya şifre.");
                }
            }
            return View(model);
        }

        // GET: /Admin/Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Admin/Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Name = model.Name,
                    Surname = model.Surname,
                    CreatedAt = DateTime.Now,
                    WalletBalance = 1000.0 // Yöneticiye test amaçlı bakiye
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Admin rolünü kontrol et ve oluştur
                    if (!await _roleManager.RoleExistsAsync("Admin"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    }

                    // Admin rolünü ata
                    await _userManager.AddToRoleAsync(user, "Admin");

                    // Oturum aç
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    TempData["success"] = "Yönetici kaydı başarılı!";
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // POST: /Admin/Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["success"] = "Yönetici oturumu kapatıldı.";
            return RedirectToAction("Login");
        }
    }
}
