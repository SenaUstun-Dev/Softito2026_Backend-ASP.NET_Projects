using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect("/Index");
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "E-posta ve şifre zorunludur.";
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Şifreler uyuşmuyor.";
                return Page();
            }

            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // 1. Tablo yoksa otomatik oluştur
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

                // 2. Kullanıcı zaten var mı kontrol et
                string checkUserSql = "SELECT COUNT(*) FROM Kullanicilar WHERE Eposta = @e";
                using (SqlCommand checkUserCmd = new SqlCommand(checkUserSql, connection))
                {
                    checkUserCmd.Parameters.AddWithValue("@e", Email);
                    int count = (int)checkUserCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        ErrorMessage = "Bu e-posta adresi zaten kullanımda.";
                        return Page();
                    }
                }

                // 3. Kullanıcıyı kaydet
                string insertSql = "INSERT INTO Kullanicilar (Eposta, Sifre) VALUES (@e, @s)";
                using (SqlCommand insertCmd = new SqlCommand(insertSql, connection))
                {
                    insertCmd.Parameters.AddWithValue("@e", Email);
                    insertCmd.Parameters.AddWithValue("@s", Password); // Test kolaylığı için şifreyi düz metin saklıyoruz
                    insertCmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Account/Login");
        }
    }
}
