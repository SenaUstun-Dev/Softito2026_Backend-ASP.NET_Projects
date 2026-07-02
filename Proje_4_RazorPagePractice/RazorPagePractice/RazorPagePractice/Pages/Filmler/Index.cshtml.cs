using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Filmler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Filmler
{
    public class IndexModel : PageModel
    {
        public List<Film> listele = new List<Film>();

        public string SearchTerm { get; set; } = string.Empty;

        public void OnGet(string? search)
        {
            SearchTerm = search ?? string.Empty;
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=FilmIzleDb;" +
                "Integrated Security=true;" +
                "TrustServerCertificate=true;";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "select * from Filmler";
                if (!string.IsNullOrEmpty(search))
                {
                    sql += " WHERE FilmAdi LIKE @s";
                }

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    if (!string.IsNullOrEmpty(search))
                    {
                        command.Parameters.AddWithValue("@s", "%" + search + "%");
                    }

                    SqlDataReader reader =
                        command.ExecuteReader();

                    while (reader.Read())
                    {
                        Film film = new Film();

                        film.FilmId =
                            "" + reader.GetInt32(0);

                        film.FilmAdi =
                            reader.GetString(1);

                        film.Tur =
                            reader.GetString(2);

                        film.Yil =
                            "" + reader.GetInt32(3);

                        listele.Add(film);
                    }
                }
            }
        }
    }
}