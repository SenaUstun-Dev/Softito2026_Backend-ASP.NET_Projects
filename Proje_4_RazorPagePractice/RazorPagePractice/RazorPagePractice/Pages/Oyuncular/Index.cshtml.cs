using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Oyuncular
{
    public class IndexModel : PageModel
    {
        public List<Oyuncu> listele = new List<Oyuncu>();

        public void OnGet()
        {
            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Oyuncular";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        listele.Add(new Oyuncu
                        {
                            OyuncuId = reader[0].ToString(),
                            AdSoyad = reader[1].ToString(),
                            Yas = reader[2].ToString()
                        });
                    }
                }
            }
        }
    }
}