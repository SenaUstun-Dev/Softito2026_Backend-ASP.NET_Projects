using AutomatProject.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomatProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionsController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetTransaction")]
        public async Task<IEnumerable<Transactions>> GetTransaction()
        {
            return await _context.Transactions.ToListAsync();
        }

        [HttpPost]
        [Route("AddTransaction")]
        public async Task<Transactions> AddTransaction(Transactions transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        [HttpPost]
        [Route("UpdateTransaction/{id}")]
        public async Task<Transactions> UpdateTransaction(Transactions transaction, int id)
        {
            _context.Entry(transaction).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return transaction;
        }

        [HttpDelete]
        [Route("DeleteTransaction/{id}")]
        public bool DeleteTransaction(int id)
        {
            bool a = false;
            var transaction = _context.Transactions.Find(id);

            if (transaction != null)
            {
                a = true;
                _context.Entry(transaction).State = EntityState.Deleted;
                _context.SaveChanges();
            }
            else
            {
                a = false;
            }

            return a;
        }
    }
}
