using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SetflixAPI.Model;

namespace SetflixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ActorsController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetActors")]
        public async Task<IEnumerable<Actor>> GetActors()
        {
            return await _context.Actors.ToListAsync();
        }

        [HttpGet]
        [Route("GetActorsById/{id}")]
        public async Task<Actor> GetActorsById(int id)
        {
            return await _context.FindAsync<Actor>(id);
        }

        [HttpPost]
        [Route("AddActors")]
        public async Task<Actor> AddActors(Actor actor)
        {
            _context.Add(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        [HttpPut]
        [Route("UpdateActors/{id}")]
        public async Task<Actor> UpdateActors(Actor actor)
        {
            _context.Update(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        [HttpDelete]
        [Route("DeleteActors/{id}")]
        public bool DeleteActor(int id)
        {
            var process = false;
            var result = _context.Actors.Find(id);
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