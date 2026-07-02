using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Oyuncular
{
    public class CreateModel : PageModel
    {
        public void OnPost()
        {
            string ad = Request.Form["AdSoyad"];
            string yas = Request.Form["Yas"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "INSERT INTO Oyuncular (AdSoyad, Yas) VALUES (@a, @y)";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@a", ad);
                    cmd.Parameters.AddWithValue("@y", yas);
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Oyuncular/Index");
        }
    }
}