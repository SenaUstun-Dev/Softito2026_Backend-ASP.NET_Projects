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
    public class SubscriptionsController : ControllerBase
    {
        private readonly string _connectionString;

        public SubscriptionsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        // GET: api/subscriptions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var db = CreateConnection();
            var subscriptions = await db.QueryAsync<Subscription>(
                "sp_GetSubscriptions",
                commandType: CommandType.StoredProcedure
            );
            return Ok(subscriptions);
        }

        // GET: api/subscriptions/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var db = CreateConnection();
            var subscription = await db.QueryFirstOrDefaultAsync<Subscription>(
                "sp_GetSubscriptionById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (subscription == null)
                return NotFound(new { Message = $"Subscription with ID {id} not found." });

            return Ok(subscription);
        }

        // POST: api/subscriptions
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Subscription subscription)
        {
            if (subscription == null)
                return BadRequest();

            using var db = CreateConnection();

            // Check if Customer exists using sp_GetCustomerById
            var customer = await db.QueryFirstOrDefaultAsync<Customer>(
                "sp_GetCustomerById",
                new { Id = subscription.CustomerId },
                commandType: CommandType.StoredProcedure
            );

            if (customer == null)
                return BadRequest(new { Message = $"Customer with ID {subscription.CustomerId} does not exist." });

            var id = await db.ExecuteScalarAsync<int>(
                "sp_CreateSubscription",
                new
                {
                    subscription.CustomerId,
                    subscription.SubscriptionType,
                    subscription.StartDate,
                    subscription.EndDate,
                    subscription.Price,
                    subscription.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            subscription.Id = id;

            return CreatedAtAction(nameof(GetById), new { id = subscription.Id }, subscription);
        }

        // PUT: api/subscriptions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Subscription subscription)
        {
            if (subscription == null || subscription.Id != id)
                return BadRequest(new { Message = "Mismatched ID or empty payload." });

            using var db = CreateConnection();

            // Check if subscription exists using sp_GetSubscriptionById
            var existingSub = await db.QueryFirstOrDefaultAsync<Subscription>(
                "sp_GetSubscriptionById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (existingSub == null)
                return NotFound(new { Message = $"Subscription with ID {id} not found." });

            // Check if Customer exists using sp_GetCustomerById
            var customer = await db.QueryFirstOrDefaultAsync<Customer>(
                "sp_GetCustomerById",
                new { Id = subscription.CustomerId },
                commandType: CommandType.StoredProcedure
            );

            if (customer == null)
                return BadRequest(new { Message = $"Customer with ID {subscription.CustomerId} does not exist." });

            await db.ExecuteAsync(
                "sp_UpdateSubscription",
                new
                {
                    subscription.Id,
                    subscription.CustomerId,
                    subscription.SubscriptionType,
                    subscription.StartDate,
                    subscription.EndDate,
                    subscription.Price,
                    subscription.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            return NoContent();
        }

        // DELETE: api/subscriptions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var db = CreateConnection();

            // Check if subscription exists using sp_GetSubscriptionById
            var existingSub = await db.QueryFirstOrDefaultAsync<Subscription>(
                "sp_GetSubscriptionById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            if (existingSub == null)
                return NotFound(new { Message = $"Subscription with ID {id} not found." });

            await db.ExecuteAsync(
                "sp_DeleteSubscription",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return Ok(new { Message = "Subscription deleted successfully." });
        }
    }
}
