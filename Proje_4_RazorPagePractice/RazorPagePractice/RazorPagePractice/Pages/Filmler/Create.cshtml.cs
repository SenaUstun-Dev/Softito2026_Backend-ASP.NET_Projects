using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Filmler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Filmler
{
    public class CreateModel : PageModel
    {
        public Film film = new Film();

        public void OnPost()
        {
            film.FilmAdi = Request.Form["FilmAdi"];
            film.Tur = Request.Form["Tur"];
            film.Yil = Request.Form["Yil"];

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
                    "insert into Filmler(FilmAdi,Tur,Yil) " +
                    "values(@FilmAdi,@Tur,@Yil)";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi",
                        film.FilmAdi);

                    command.Parameters.AddWithValue("@Tur",
                        film.Tur);

                    command.Parameters.AddWithValue("@Yil",
                        film.Yil);

                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Filmler/Index");
        }
    }
}