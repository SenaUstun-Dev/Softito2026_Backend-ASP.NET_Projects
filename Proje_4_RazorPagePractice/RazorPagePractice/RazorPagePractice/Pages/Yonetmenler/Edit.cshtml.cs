using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Yonetmenler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Yonetmenler
{
    public class EditModel : PageModel
    {
        public Yonetmen yonetmen =
            new Yonetmen();

        public void OnGet()
        {
            string ID =
                Request.Query["ID"];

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
                    "select * from Yonetmenler " +
                    "where YonetmenId=@ID";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ID", ID);

                    SqlDataReader reader =
                        command.ExecuteReader();

                    if (reader.Read())
                    {
                        yonetmen.YonetmenId =
                            "" + reader.GetInt32(0);

                        yonetmen.AdSoyad =
                            reader.GetString(1);

                        yonetmen.Ulke =
                            reader.GetString(2);
                    }
                }
            }
        }

        public void OnPost()
        {
            yonetmen.YonetmenId =
                Request.Form["YonetmenId"];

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
                    "update Yonetmenler " +
                    "set AdSoyad=@AdSoyad," +
                    "Ulke=@Ulke " +
                    "where YonetmenId=@ID";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AdSoyad",
                        yonetmen.AdSoyad);

                    command.Parameters.AddWithValue(
                        "@Ulke",
                        yonetmen.Ulke);

                    command.Parameters.AddWithValue(
                        "@ID",
                        yonetmen.YonetmenId);

                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect(
                "/Yonetmenler/Index");
        }
    }
}