using AutomatProject.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomatProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetProduct")]
        public async Task<IEnumerable<Products>> GetProduct()
        {
            return await _context.Products.ToListAsync();
        }

        [HttpPost]
        [Route("AddProduct")]
        public async Task<Products> AddProduct(Products product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        [HttpPost]
        [Route("UpdateProduct/{id}")]
        public async Task<Products> UpdateProduct(Products product, int id)
        {
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return product;
        }

        [HttpDelete]
        [Route("DeleteProduct/{id}")]
        public bool DeleteProduct(int id)
        {
            bool a = false;
            var product = _context.Products.Find(id);

            if (product != null)
            {
                a = true;
                _context.Entry(product).State = EntityState.Deleted;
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
