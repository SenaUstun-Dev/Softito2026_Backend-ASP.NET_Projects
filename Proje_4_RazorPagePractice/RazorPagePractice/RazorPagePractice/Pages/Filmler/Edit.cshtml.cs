using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Filmler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Filmler
{
    public class EditModel : PageModel
    {
        public Film film = new Film();

        public void OnGet()
        {
            string ID = Request.Query["ID"];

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
                    "select * from Filmler where FilmId=@ID";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ID", ID);

                    SqlDataReader reader =
                        command.ExecuteReader();

                    if (reader.Read())
                    {
                        film.FilmId =
                            "" + reader.GetInt32(0);

                        film.FilmAdi =
                            reader.GetString(1);

                        film.Tur =
                            reader.GetString(2);

                        film.Yil =
                            "" + reader.GetInt32(3);
                    }
                }
            }
        }

        public void OnPost()
        {
            film.FilmId = Request.Form["FilmId"];
            film.FilmAdi = Request.Form["FilmAdi"];
            film.Tur = Request.Form["Tur"];
            film.Yil = Request.Form["Yil"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=FilmDB;" +
                "Integrated Security=true;" +
                "TrustServerCertificate=true;";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string sql =
                    "update Filmler " +
                    "set FilmAdi=@FilmAdi," +
                    "Tur=@Tur," +
                    "Yil=@Yil " +
                    "where FilmId=@ID";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi", film.FilmAdi);
                    command.Parameters.AddWithValue("@Tur", film.Tur);
                    command.Parameters.AddWithValue("@Yil", film.Yil);
                    command.Parameters.AddWithValue("@ID", film.FilmId);

                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Filmler/Index");
        }
    }
}