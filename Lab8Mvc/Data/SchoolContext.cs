using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Models;
namespace Lab8Mvc.Data;
public partial class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Department>().Property(x=>x.Budget).HasPrecision(18,2);
        b.Entity<Enrollment>().Property(x=>x.Grade).HasPrecision(3,2);
        b.Entity<Course>().HasOne(x=>x.Department).WithMany(x=>x.Courses).HasForeignKey(x=>x.DepartmentID).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Enrollment>().HasOne(x=>x.Course).WithMany(x=>x.Enrollments).HasForeignKey(x=>x.CourseID).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Enrollment>().HasOne(x=>x.Student).WithMany(x=>x.Enrollments).HasForeignKey(x=>x.StudentID).OnDelete(DeleteBehavior.Restrict);
    }
}
