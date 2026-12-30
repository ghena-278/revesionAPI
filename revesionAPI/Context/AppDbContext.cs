using Microsoft.EntityFrameworkCore;
using revesionAPI.Models;

namespace revesionAPI.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Guest> guests { get; set; }
        public DbSet<Room> rooms { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<Department> departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>()
                .HasMany(o => o.Staffs)
                .WithMany(o => o.Guests);
            modelBuilder.Entity<Guest>()
                .HasOne(o => o.Room).
                WithOne(o => o.Guest).HasForeignKey<Guest>(o=>o.RoomId);
            modelBuilder.Entity<Staff>()
                .HasOne(o => o.Department)
                .WithMany(o => o.Staffs)
                .HasForeignKey(o=>o.DepartmentId);
           

            base.OnModelCreating(modelBuilder);
        }
    }
}
