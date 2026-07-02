using Microsoft.EntityFrameworkCore;
using NeGiysem.Models;

namespace NeGiysem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Wardrobe> Wardrobes { get; set; }

        public DbSet<Clothing> Clothings { get; set; }

        public DbSet<ClothingWardrobe> ClothingWardrobes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClothingWardrobe>()
                .HasKey(x => new
                {
                    x.ClothingId,
                    x.WardrobeId
                });

            modelBuilder.Entity<ClothingWardrobe>()
                .HasOne(x => x.Clothing)
                .WithMany(x => x.ClothingWardrobes)
                .HasForeignKey(x => x.ClothingId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ClothingWardrobe>()
                .HasOne(x => x.Wardrobe)
                .WithMany(x => x.ClothingWardrobes)
                .HasForeignKey(x => x.WardrobeId)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}