using Microsoft.EntityFrameworkCore;
using Online_Course_Registration_System.Models;

namespace Online_Course_Registration_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure TPH (Table Per Hierarchy) inheritance
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Student>("Student")
                .HasValue<Admin>("Admin");

            // Configure relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed default admin
            modelBuilder.Entity<Admin>().HasData(new Admin
            {
                Id = 1,
                Email = "admin@university.edu",
                Password = "admin123",
                FullName = "System Administrator",
                Department = "Computer Science",
                StaffId = "ADM001"
            });

            // Seed sample courses
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, CourseCode = "CS101", CourseName = "Introduction to Computer Science", Description = "Fundamentals of computing and programming concepts", Credits = 3 },
                new Course { CourseId = 2, CourseCode = "CS201", CourseName = "Data Structures & Algorithms", Description = "Study of data organization and efficient algorithms", Credits = 4 },
                new Course { CourseId = 3, CourseCode = "CS301", CourseName = "Database Management Systems", Description = "Design and implementation of database systems", Credits = 3 },
                new Course { CourseId = 4, CourseCode = "CS401", CourseName = "Software Engineering", Description = "Principles and practices of software development", Credits = 3 },
                new Course { CourseId = 5, CourseCode = "CS501", CourseName = "Artificial Intelligence", Description = "Introduction to AI concepts and machine learning", Credits = 4 },
                new Course { CourseId = 6, CourseCode = "CS601", CourseName = "Web Development", Description = "Modern web application development technologies", Credits = 3 },
                new Course { CourseId = 7, CourseCode = "CS701", CourseName = "Cybersecurity", Description = "Network security and ethical hacking fundamentals", Credits = 3 },
                new Course { CourseId = 8, CourseCode = "MT101", CourseName = "Calculus I", Description = "Differential and integral calculus", Credits = 4 },
                new Course { CourseId = 9, CourseCode = "MT201", CourseName = "Linear Algebra", Description = "Vectors, matrices, and linear transformations", Credits = 3 },
                new Course { CourseId = 10, CourseCode = "MT301", CourseName = "Discrete Mathematics", Description = "Logic, sets, relations, and graph theory", Credits = 3 }
            );
        }
    }
}
