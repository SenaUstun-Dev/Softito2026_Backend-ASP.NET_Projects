using AutomatProject.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomatProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenancesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenancesController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetMaintenance")]
        public async Task<IEnumerable<Maintenances>> GetMaintenance()
        {
            return await _context.Maintenances.ToListAsync();
        }

        [HttpPost]
        [Route("AddMaintenance")]
        public async Task<Maintenances> AddMaintenance(Maintenances maintenance)
        {
            _context.Maintenances.Add(maintenance);
            await _context.SaveChangesAsync();
            return maintenance;
        }

        [HttpPost]
        [Route("UpdateMaintenance/{id}")]
        public async Task<Maintenances> UpdateMaintenance(Maintenances maintenance, int id)
        {
            _context.Entry(maintenance).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return maintenance;
        }

        [HttpDelete]
        [Route("DeleteMaintenance/{id}")]
        public bool DeleteMaintenance(int id)
        {
            bool a = false;
            var maintenance = _context.Maintenances.Find(id);

            if (maintenance != null)
            {
                a = true;
                _context.Entry(maintenance).State = EntityState.Deleted;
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
