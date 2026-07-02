using AutomatProject.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomatProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendingMachinesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendingMachinesController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetVendingMachine")]
        public async Task<IEnumerable<VendingMachines>> GetVendingMachine()
        {
            return await _context.VendingMachines.ToListAsync();
        }

        [HttpPost]
        [Route("AddVendingMachine")]
        public async Task<VendingMachines> AddVendingMachine(VendingMachines vendingMachine)
        {
            _context.VendingMachines.Add(vendingMachine);
            await _context.SaveChangesAsync();
            return vendingMachine;
        }

        [HttpPost]
        [Route("UpdateVendingMachine/{id}")]
        public async Task<VendingMachines> UpdateVendingMachine(VendingMachines vendingMachine, int id)
        {
            _context.Entry(vendingMachine).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return vendingMachine;
        }

        [HttpDelete]
        [Route("DeleteVendingMachine/{id}")]
        public bool DeleteVendingMachine(int id)
        {
            bool a = false;
            var vendingMachine = _context.VendingMachines.Find(id);

            if (vendingMachine != null)
            {
                a = true;
                _context.Entry(vendingMachine).State = EntityState.Deleted;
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
