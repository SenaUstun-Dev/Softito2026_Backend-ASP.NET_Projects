using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Yonetmenler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Yonetmenler
{
    public class CreateModel : PageModel
    {
        public Yonetmen yonetmen =
            new Yonetmen();

        public void OnPost()
        {
            yonetmen.AdSoyad =
                Request.Form["AdSoyad"];

            yonetmen.Ulke =
                Request.Form["Ulke"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=FilmIzleDb;" +
                "Integrated Security=true;" +
                "TrustServerCertificate=true;";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string sql =
                    "insert into Yonetmenler" +
                    "(AdSoyad,Ulke) " +
                    "values(@AdSoyad,@Ulke)";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AdSoyad",
                        yonetmen.AdSoyad);

                    command.Parameters.AddWithValue(
                        "@Ulke",
                        yonetmen.Ulke);

                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect(
                "/Yonetmenler/Index");
        }
    }
}