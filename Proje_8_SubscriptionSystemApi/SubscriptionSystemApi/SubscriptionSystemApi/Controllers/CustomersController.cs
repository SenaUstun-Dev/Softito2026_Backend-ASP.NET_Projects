using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Dapper;
using SubscriptionSystemApi.Models;

namespace SubscriptionSystemApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly string _connectionString;

        public CustomersController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        // GET: api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var db = CreateConnection();
            var customers = await db.QueryAsync<Customer>(
                "sp_GetCustomers",
                commandType: CommandType.StoredProcedure
            );
            return Ok(customers);
        }

        // GET: api/customers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var db = CreateConnection();
            var customer = await db.QueryFirstOrDefaultAsync<Customer>(
                "sp_GetCustomerById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (customer == null)
                return NotFound(new { Message = $"Customer with ID {id} not found." });

            return Ok(customer);
        }

        // POST: api/customers
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (customer == null)
                return BadRequest();

            using var db = CreateConnection();
            var id = await db.ExecuteScalarAsync<int>(
                "sp_CreateCustomer",
                new
                {
                    customer.FirstName,
                    customer.LastName,
                    customer.Email,
                    customer.PhoneNumber,
                    customer.CreatedAt,
                    customer.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            customer.Id = id;

            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        // PUT: api/customers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
        {
            if (customer == null || customer.Id != id)
                return BadRequest(new { Message = "Mismatched ID or empty payload." });

            using var db = CreateConnection();

            // Check if customer exists using sp_GetCustomerById
            var existing = await db.QueryFirstOrDefaultAsync<Customer>(
                "sp_GetCustomerById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (existing == null)
                return NotFound(new { Message = $"Customer with ID {id} not found." });

            await db.ExecuteAsync(
                "sp_UpdateCustomer",
                new
                {
                    customer.Id,
                    customer.FirstName,
                    customer.LastName,
                    customer.Email,
                    customer.PhoneNumber,
                    customer.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            return NoContent();
        }

        // DELETE: api/customers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var db = CreateConnection();

            // Check if customer exists using sp_GetCustomerById
            var existing = await db.QueryFirstOrDefaultAsync<Customer>(
                "sp_GetCustomerById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (existing == null)
                return NotFound(new { Message = $"Customer with ID {id} not found." });

            await db.ExecuteAsync(
                "sp_DeleteCustomer",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return Ok(new { Message = "Customer deleted successfully." });
        }
    }
}
