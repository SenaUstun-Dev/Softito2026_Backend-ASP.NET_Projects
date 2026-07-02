using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Oyuncular
{
    public class DeleteModel : PageModel
    {
        public void OnGet()
        {
            string id = Request.Query["ID"];

            string connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=FilmIzleDb;Integrated Security=true;TrustServerCertificate=true;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Oyuncular WHERE OyuncuId=@id";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Oyuncular/Index");
        }
    }
}