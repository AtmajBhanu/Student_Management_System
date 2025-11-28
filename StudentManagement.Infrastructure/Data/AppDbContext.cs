

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Identity;

namespace StudentManagement.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(s =>
            {
                s.HasKey(x => x.Id);
                s.Property(x => x.Name).IsRequired().HasMaxLength(150);
                s.Property(x => x.Email).IsRequired().HasMaxLength(150);
                s.Property(x => x.Status).IsRequired();
            });

            modelBuilder.Entity<Course>(c =>
            {
                c.HasKey(x => x.Id);
                c.Property(x => x.Title).IsRequired().HasMaxLength(200);
                c.Property(x => x.Credits).IsRequired();
                c.Property(x => x.Level).IsRequired();
            });

            modelBuilder.Entity<Enrollment>(e =>
            {
                e.HasKey(x => new { x.StudentId, x.CourseId });

                e.HasOne(x => x.Student)
                .WithMany(e => e.Enrollments)
                .HasForeignKey(s => s.StudentId);

                e.HasOne(x => x.Course)
                .WithMany(e => e.Enrollments)
                .HasForeignKey(c => c.CourseId);
            });
        }
    }
}
