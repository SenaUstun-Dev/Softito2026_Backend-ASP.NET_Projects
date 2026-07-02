using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SetflixAPI.Model;

namespace SetflixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FAQsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FAQsController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetFAQs")]
        public async Task<IEnumerable<FAQ>> GetFAQs()
        {
            return await _context.FAQs.ToListAsync();
        }

        [HttpGet]
        [Route("GetFAQsById/{id}")]
        public async Task<FAQ> GetFAQsById(int id)
        {
            return await _context.FindAsync<FAQ>(id);
        }

        [HttpPost]
        [Route("AddFAQs")]
        public async Task<FAQ> AddFAQs(FAQ faq)
        {
            _context.Add(faq);
            await _context.SaveChangesAsync();
            return faq;
        }

        [HttpPut]
        [Route("UpdateFAQs/{id}")]
        public async Task<FAQ> UpdateFAQs(FAQ faq)
        {
            _context.Update(faq);
            await _context.SaveChangesAsync();
            return faq;
        }

        [HttpDelete]
        [Route("DeleteFAQs/{id}")]
        public bool DeleteFAQ(int id)
        {
            var process = false;
            var result = _context.FAQs.Find(id);
            if (result != null)
            {
                process = true;
                _context.Remove(result);
                _context.SaveChanges();
            }
            else
            {
                return process;
            }
            return process;
        }
    }
}