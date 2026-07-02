using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Oyuncular
{
    public class EditModel : PageModel
    {
        public Oyuncu oyuncu = new Oyuncu();

        public void OnGet()
        {
            string id = Request.Query["ID"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Oyuncular WHERE OyuncuId=@id";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        oyuncu.OyuncuId = reader[0].ToString();
                        oyuncu.AdSoyad = reader[1].ToString();
                        oyuncu.Yas = reader[2].ToString();
                    }
                }
            }
        }

        public void OnPost()
        {
            string id = Request.Form["OyuncuId"];
            string ad = Request.Form["AdSoyad"];
            string yas = Request.Form["Yas"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE Oyuncular SET AdSoyad=@a, Yas=@y WHERE OyuncuId=@id";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@a", ad);
                    cmd.Parameters.AddWithValue("@y", yas);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Oyuncular/Index");
        }
    }
}