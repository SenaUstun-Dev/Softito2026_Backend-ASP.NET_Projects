using Microsoft.EntityFrameworkCore;

namespace AutomatProject.Model
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }

        public DbSet<Products> Products { get; set; }

        public DbSet<Maintenances> Maintenances { get; set; }

        public DbSet<Transactions> Transactions { get; set; }

        public DbSet<VendingMachines> VendingMachines { get; set; }
    }
}
