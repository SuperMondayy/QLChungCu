using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLChungCu.Presenter;

namespace QLChungCu.Model
{
    internal class QLPhongTroContext : DbContext
    {
        public QLPhongTroContext(DbContextOptions<QLPhongTroContext> options)
        : base(options)
        {
        }
        public QLPhongTroContext()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            
                optionsBuilder.UseSqlServer("Server=ADMIN-PC;Database=QLPhongTroDB;Trusted_Connection=True;TrustServerCertificate=True;");

            
        }
        public DbSet<KhachThue> KhachThues { get; set; }
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<HopDong> HopDongs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Thêm user mặc định (ví dụ để test login)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "123456", Role = "Admin" }
            );
        }
    }
}
