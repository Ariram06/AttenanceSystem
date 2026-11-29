using AttendanceManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.DepartmentId);

                entity.Property(d => d.DepartmentName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(d => d.Description)
                      .HasMaxLength(250);
            });
        }
    }
}