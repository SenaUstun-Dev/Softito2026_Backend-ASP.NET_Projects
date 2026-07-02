using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace RazorPagePractice.Pages.Yonetmenler
{
    public class DeleteModel : PageModel
    {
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
                    "delete from Yonetmenler " +
                    "where YonetmenId=@ID";

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ID", ID);

                    command.ExecuteNonQuery();
                }
            }

            Response.Redirect(
                "/Yonetmenler/Index");
        }
    }
}