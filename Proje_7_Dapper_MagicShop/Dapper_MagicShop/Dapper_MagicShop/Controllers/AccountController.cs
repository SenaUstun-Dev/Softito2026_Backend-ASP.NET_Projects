using Dapper;
using Dapper_MagicShop.Context;
using Dapper_MagicShop.Helpers;
using Dapper_MagicShop.Models;
using Dapper_MagicShop.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq; // FirstOrDefault() kullanabilmek için eklendi
using System.Security.Claims;
using System.Threading.Tasks;

namespace Dapper_MagicShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly MagicShopDbContext _context;

        public AccountController(MagicShopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // 1. Şifreyi güvenli şekilde hashle
            string hashedPw = PasswordHasher.HashPassword(model.Password);

            // 2. SP parametrelerini hazırla
            var parameters = new DynamicParameters();
            parameters.Add("FirstName", model.FirstName);
            parameters.Add("LastName", model.LastName);
            parameters.Add("Email", model.Email);
            parameters.Add("PasswordHash", hashedPw);
            parameters.Add("Role", model.Role);

            // 3. Güçlendirilmiş Context metodunu çağır (Bağlantı yönetimini Context'e bıraktık)
            await _context.ExecuteReturnAsync("sp_RegisterWitch", parameters);

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var parameters = new DynamicParameters();
            parameters.Add("Email", model.Email);

            // 1. Güçlendirilmiş Context üzerinden asenkron listeleme metodunu tetikle
            var witchList = await _context.ListelemeAsync<Student>("sp_GetWitchByEmail", parameters);
            var witch = witchList.FirstOrDefault(); // Gelen listeden ilk kullanıcıyı seç

            // 2. Kullanıcı var mı ve şifre doğru mu kontrol et
            if (witch != null && PasswordHasher.VerifyPassword(model.Password, witch.PasswordHash))
            {
                // Kullanıcı kimlik bilgilerini (Claims) paketle
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, witch.Id.ToString()),
                    new Claim(ClaimTypes.Name, witch.FirstName + " " + witch.LastName),
                    new Claim(ClaimTypes.Email, witch.Email),
                    new Claim(ClaimTypes.Role, witch.Role) // 'Teacher' ya da 'Student'
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Tarayıcı oturumunu (Cookie tabanlı Auth) başlat
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı, büyü bozuldu!");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            // Oturumu tamamen sonlandır ve çerezleri temizle
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}