using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SetflixAPI.Model;

namespace SetflixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TVShowsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TVShowsController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetTVShows")]
        public async Task<IEnumerable<TVShow>> GetTVShows()
        {
            return await _context.TVShows.ToListAsync();
        }

        [HttpGet]
        [Route("GetTVShowsById/{id}")]
        public async Task<TVShow> GetTVShowsById(int id)
        {
            return await _context.FindAsync<TVShow>(id);
        }

        [HttpPost]
        [Route("AddTVShows")]
        public async Task<TVShow> AddTVShows(TVShow tvShow)
        {
            _context.Add(tvShow);
            await _context.SaveChangesAsync();
            return tvShow;
        }

        [HttpPut]
        [Route("UpdateTVShows/{id}")]
        public async Task<TVShow> UpdateTVShows(TVShow tvShow)
        {
            _context.Update(tvShow);
            await _context.SaveChangesAsync();
            return tvShow;
        }

        [HttpDelete]
        [Route("DeleteTVShows/{id}")]
        public bool DeleteTVShow(int id)
        {
            var process = false;
            var result = _context.TVShows.Find(id);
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