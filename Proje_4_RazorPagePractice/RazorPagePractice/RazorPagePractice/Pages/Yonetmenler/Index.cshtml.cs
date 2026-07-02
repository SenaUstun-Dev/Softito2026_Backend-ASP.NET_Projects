using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagePractice.Pages.Yonetmenler;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Yonetmenler
{
    public class IndexModel : PageModel
    {
        public List<Yonetmen> listele = new List<Yonetmen>();

        public void OnGet()
        {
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
                    "select * from Yonetmenler";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    SqlDataReader reader =
                        command.ExecuteReader();

                    while (reader.Read())
                    {
                        Yonetmen yonetmen =
                            new Yonetmen();

                        yonetmen.YonetmenId =
                            "" + reader.GetInt32(0);

                        yonetmen.AdSoyad =
                            reader.GetString(1);

                        yonetmen.Ulke =
                            reader.GetString(2);

                        listele.Add(yonetmen);
                    }
                }
            }
        }
    }
}