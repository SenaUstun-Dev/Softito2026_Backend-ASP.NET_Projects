using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SetflixAPI.Model;

namespace SetflixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetMovies")]
        public async Task<IEnumerable<Movie>> GetMovie() 
        {
            return await _context.Movies.ToListAsync();
        }

        [HttpGet]
        [Route("GetMoviesById/{id}")]
        public async Task<Movie> GetMovieById(int id)
        {
            return await _context.FindAsync<Movie>(id);
        }

        [HttpPost]
        [Route("AddMovies")]
        public async Task<Movie> AddMovies(Movie movie)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        [HttpPut]
        [Route("UpdateMovie/{id}")]
        public async Task<Movie> UpdateMovies(Movie movie)
        {
            _context.Update(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        [HttpDelete]
        [Route("DeleteMovies/{id}")]
        public bool DeleteMovie(int id)
        {
            var process = false;
            var result = _context.Movies.Find(id);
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