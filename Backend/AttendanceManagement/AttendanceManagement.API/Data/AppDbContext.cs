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

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department configuration
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.DepartmentId);

                entity.Property(d => d.DepartmentName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(d => d.Description)
                    .HasMaxLength(250);
            });

            // Student configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.StudentName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(s => s.Phone)
                    .HasMaxLength(15);

                // Student belongs to one Department
                entity.HasOne(s => s.Department)
                    .WithMany()
                    .HasForeignKey(s => s.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Subject configuration
modelBuilder.Entity<Subject>(entity =>
{
    entity.HasKey(s => s.SubjectId);

    entity.Property(s => s.SubjectName)
        .IsRequired()
        .HasMaxLength(100);

    entity.Property(s => s.SubjectCode)
        .IsRequired()
        .HasMaxLength(20);

    entity.HasIndex(s => s.SubjectCode)
        .IsUnique();

    // Subject belongs to one Department
    entity.HasOne(s => s.Department)
        .WithMany()
        .HasForeignKey(s => s.DepartmentId)
        .OnDelete(DeleteBehavior.Restrict);
});



// Attendance configuration
modelBuilder.Entity<Attendance>(entity =>
{
    entity.HasKey(a => a.AttendanceId);

    entity.Property(a => a.AttendanceDate)
        .IsRequired()
        .HasColumnType("date");

    entity.Property(a => a.Status)
        .IsRequired()
        .HasMaxLength(10);

    // One student can have many attendance records
    entity.HasOne(a => a.Student)
        .WithMany()
        .HasForeignKey(a => a.StudentId)
        .OnDelete(DeleteBehavior.Restrict);

    // One subject can have many attendance records
    entity.HasOne(a => a.Subject)
        .WithMany()
        .HasForeignKey(a => a.SubjectId)
        .OnDelete(DeleteBehavior.Restrict);

    // Prevent duplicate attendance for the same student,
    // subject and date
    entity.HasIndex(a => new
    {
        a.StudentId,
        a.SubjectId,
        a.AttendanceDate
    }).IsUnique();
});

        }
    }
}