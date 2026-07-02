using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Dapper_MagicShop.Context
{
    public class MagicShopDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public MagicShopDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
            // appsettings.json dosyasındaki DefaultConnection alanını okur
            _connectionString = _configuration.GetConnectionString("Default");
        }

        public async Task ExecuteReturnAsync(string procName, DynamicParameters param = null)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                if (db.State == ConnectionState.Closed)
                    await db.OpenAsync();

                // Stored Procedure türünde komutu asenkron olarak çalıştırır
                await db.ExecuteAsync(procName, param, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<T>> ListelemeAsync<T>(string procName, DynamicParameters param = null)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                if (db.State == ConnectionState.Closed)
                    await db.OpenAsync();

                return await db.QueryAsync<T>(procName, param, commandType: CommandType.StoredProcedure);
            }
        }
    }
}