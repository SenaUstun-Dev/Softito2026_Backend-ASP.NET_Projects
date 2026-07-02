using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using SubscriptionSystemMvc.Models;

namespace SubscriptionSystemMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString;

        public AccountController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=SubscriptionSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true";
        }

        private async Task EnsureUsersTableExists()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"
                    IF OBJECT_ID('Users', 'U') IS NULL 
                    CREATE TABLE Users (
                        Id INT IDENTITY PRIMARY KEY, 
                        Email NVARCHAR(100) UNIQUE NOT NULL, 
                        Password NVARCHAR(100) NOT NULL, 
                        FirstName NVARCHAR(50) NOT NULL, 
                        LastName NVARCHAR(50) NOT NULL
                    )";
                await connection.ExecuteAsync(sql);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await EnsureUsersTableExists();

            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
                var user = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { model.Email, model.Password });

                if (user != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, (string)user.Email),
                        new Claim(ClaimTypes.GivenName, (string)user.FirstName + " " + (string)user.LastName)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await EnsureUsersTableExists();

            using (var connection = new SqlConnection(_connectionString))
            {
                // Kullanıcı var mı kontrolü
                string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                int count = await connection.ExecuteScalarAsync<int>(checkSql, new { model.Email });
                if (count > 0)
                {
                    ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanımda.");
                    return View(model);
                }

                string insertSql = "INSERT INTO Users (Email, Password, FirstName, LastName) VALUES (@Email, @Password, @FirstName, @LastName)";
                await connection.ExecuteAsync(insertSql, new
                {
                    model.Email,
                    model.Password, // Test amaçlı düz metin olarak şifrelenmektedir
                    model.FirstName,
                    model.LastName
                });
            }

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
