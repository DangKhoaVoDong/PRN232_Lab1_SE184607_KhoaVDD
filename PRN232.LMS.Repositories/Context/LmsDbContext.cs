using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PRN232.LMS.Repositories.Context
{
    public class LmsDbContext : DbContext
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Semester> Semesters { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Semester Configuration
            modelBuilder.Entity<Semester>(entity =>
            {
                entity.ToTable("Semester");
                entity.HasKey(e => e.SemesterId);
                entity.Property(e => e.SemesterId).HasColumnName("SemesterId");
                entity.Property(e => e.SemesterName).HasColumnName("SemesterName").HasMaxLength(100);
                entity.Property(e => e.StartDate).HasColumnName("StartDate");
                entity.Property(e => e.EndDate).HasColumnName("EndDate");
                entity.HasData(SeedData.Semesters);
            });

            // 2. Course Configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("Course");
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.CourseId).HasColumnName("CourseId");
                entity.Property(e => e.CourseName).HasColumnName("CourseName").HasMaxLength(100);
                entity.Property(e => e.SemesterId).HasColumnName("SemesterId");
                entity.HasData(SeedData.Courses);

                entity.HasOne(e => e.Semester)
                    .WithMany(s => s.Courses)
                    .HasForeignKey(e => e.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // 3. Subject Configuration
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subject");
                entity.HasKey(e => e.SubjectId);
                entity.Property(e => e.SubjectId).HasColumnName("SubjectId");
                entity.Property(e => e.SubjectCode).HasColumnName("SubjectCode").HasMaxLength(20);
                entity.Property(e => e.SubjectName).HasColumnName("SubjectName").HasMaxLength(100);
                entity.Property(e => e.Credit).HasColumnName("Credit");
                entity.HasData(SeedData.Subjects);
            });

            // 4. Student Configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Student");
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.StudentId).HasColumnName("StudentId");
                entity.Property(e => e.FullName).HasColumnName("FullName").HasMaxLength(100);
                entity.Property(e => e.Email).HasColumnName("Email").HasMaxLength(100);
                entity.Property(e => e.DateOfBirth).HasColumnName("DateOfBirth");
                entity.HasData(SeedData.Students);
            });

            // 5. Enrollment Configuration
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.ToTable("Enrollment");
                entity.HasKey(e => e.EnrollmentId);
                entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentId");
                entity.Property(e => e.StudentId).HasColumnName("StudentId");
                entity.Property(e => e.CourseId).HasColumnName("CourseId");
                entity.Property(e => e.EnrollDate).HasColumnName("EnrollDate");
                entity.Property(e => e.Status).HasColumnName("Status").HasMaxLength(20);
                entity.HasData(SeedData.Enrollments);

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}