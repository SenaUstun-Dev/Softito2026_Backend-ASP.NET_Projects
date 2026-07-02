using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RazorPagePractice.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect("/Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "E-posta ve şifre zorunludur.";
                return Page();
            }

            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Kullanıcı tablo denetimi (tablo yoksa boş döner)
                string checkTableSql = @"
                    IF OBJECT_ID('Kullanicilar', 'U') IS NULL 
                    CREATE TABLE Kullanicilar (
                        Id INT IDENTITY PRIMARY KEY, 
                        Eposta NVARCHAR(100) UNIQUE NOT NULL, 
                        Sifre NVARCHAR(100) NOT NULL
                    )";
                using (SqlCommand checkCmd = new SqlCommand(checkTableSql, connection))
                {
                    checkCmd.ExecuteNonQuery();
                }

                string selectSql = "SELECT COUNT(*) FROM Kullanicilar WHERE Eposta = @e AND Sifre = @s";
                using (SqlCommand cmd = new SqlCommand(selectSql, connection))
                {
                    cmd.Parameters.AddWithValue("@e", Email);
                    cmd.Parameters.AddWithValue("@s", Password);

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, Email)
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                        return RedirectToPage("/Index");
                    }
                    else
                    {
                        ErrorMessage = "Geçersiz e-posta veya şifre.";
                    }
                }
            }

            return Page();
        }
    }
}
