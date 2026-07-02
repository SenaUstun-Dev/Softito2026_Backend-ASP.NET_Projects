using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using OnlineLectureManagement.Model.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineLectureManagement.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public new DbSet<User> Users { get; set; }
        public DbSet<CourseProgram> Programs { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<ProgramUser> ProgramUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ProgramUser (Çoka Çok İlişki Ara Tablo Ayarları)
            modelBuilder.Entity<ProgramUser>()
                .HasKey(x => new { x.UserId, x.ProgramId });

            modelBuilder.Entity<ProgramUser>()
                .HasOne(x => x.User)
                .WithMany(x => x.ProgramUsers)
                .HasForeignKey(x => x.UserId);

            modelBuilder.Entity<ProgramUser>()
                .HasOne(x => x.CourseProgram)
                .WithMany(x => x.ProgramUsers)
                .HasForeignKey(x => x.ProgramId);

            // Lesson - CourseProgram (Bire Çok İlişki Ayarı)
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.CourseProgram)
                .WithMany(p => p.Lessons) // CourseProgram içindeki ICollection<Lesson> ile bağladık
                .HasForeignKey(l => l.ProgramId); // Gerçek FK property adını 'ProgramId' olarak düzelttik

            base.OnModelCreating(modelBuilder);
        }
    }
}