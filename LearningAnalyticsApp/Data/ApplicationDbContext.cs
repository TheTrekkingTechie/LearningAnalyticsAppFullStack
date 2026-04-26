using LearningAnalyticsApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LearningAnalyticsApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<StudentDemographics> StudentDemographics { get; set; }

        public DbSet<Lecturer> Lecturers { get; set; }

        public DbSet<Module> Modules { get; set; }

        public DbSet<ModuleLecturer> ModuleLecturers { get; set; }

        public DbSet<StudentModule> StudentModules { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Assessment> Assessments { get; set; }

        public DbSet<Marks> Marks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Configure the one-to-one relationship between Student and StudentDemographics

            builder.Entity<StudentDemographics>()
                .HasKey(sd => sd.StudentID); // PK is also FK

            builder.Entity<Student>()
                .HasOne(s => s.StudentDemographics)
                .WithOne(sd => sd.Student)
                .HasForeignKey<StudentDemographics>(sd => sd.StudentID);

            builder.Entity<ModuleLecturer>()
                .HasKey(ml => new { ml.ModuleID, ml.LecturerId }); // Composite primary key)

            builder.Entity<StudentModule>()
                .HasKey(sm => new { sm.StudentID, sm.ModuleID }); // Composite primary key
        }

    }
}
