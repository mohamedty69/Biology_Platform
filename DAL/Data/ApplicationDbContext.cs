using DAL.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions option) : base(option)
        { 
        }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Chapter> Chapters { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<StudentAssessmentAttempt> StudentAssessmentAttempts { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
        public DbSet<DAL.Model.Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // ============ Relationships ============
            builder.Entity<ApplicationUser>()
                .HasOne(e => e.EducationalLevel)
                .WithMany(u => u.ApplicationUsers)
                .HasForeignKey(e => e.EducationalLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Course>()
                .HasOne(c => c.EducationalLevel)
                .WithMany(e => e.Courses)
                .HasForeignKey(c => c.EducationalLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course -> Chapters (one-to-many)
            builder.Entity<Chapter>()
                .HasOne(ch => ch.Course)
                .WithMany(c => c.Chapters)
                .HasForeignKey(ch => ch.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Chapter -> Lessons (one-to-many)
            builder.Entity<Lesson>()
                .HasOne(l => l.Chapter)
                .WithMany(ch => ch.Lessons)
                .HasForeignKey(l => l.ChapterId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson -> Tasks (one-to-many)
            builder.Entity<DAL.Model.Task>()
                .HasOne(t => t.Lesson)
                .WithMany(l => l.Tasks)
                .HasForeignKey(t => t.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optional one-to-one: Lesson <-> Assessment (LessonQuiz)
            builder.Entity<Assessment>()
                .HasOne(a => a.Lesson)
                .WithOne(l => l.Assessment)
                .HasForeignKey<Assessment>(a => a.LessonId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Optional one-to-one: Chapter <-> Assessment (ChapterExam)
            builder.Entity<Assessment>()
                .HasOne(a => a.Chapter)
                .WithOne(ch => ch.Assessment)
                .HasForeignKey<Assessment>(a => a.ChapterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Optional one-to-one: Course <-> Assessment (CourseExam)
            builder.Entity<Assessment>()
                .HasOne(a => a.Course)
                .WithOne(c => c.Assessment)
                .HasForeignKey<Assessment>(a => a.CourseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Assessment -> Questions (one-to-many)
            builder.Entity<Question>()
                .HasOne(q => q.Assessment)
                .WithMany(a => a.Questions)
                .HasForeignKey(q => q.AssessmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Question -> Choices (one-to-many)
            builder.Entity<Choice>()
                .HasOne(c => c.Question)
                .WithMany(q => q.Choices)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Task -> HomeworkSubmissions (one-to-many)
            builder.Entity<HomeworkSubmission>()
                .HasOne(hs => hs.Task)
                .WithMany(t => t.HomeworkSubmissions)
                .HasForeignKey(hs => hs.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // User (Student) -> HomeworkSubmissions (one-to-many)
            builder.Entity<HomeworkSubmission>()
                .HasOne(hs => hs.ApplicationUser)
                .WithMany(u => u.HomeworkSubmissions)
                .HasForeignKey(hs => hs.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User (Student) -> StudentAssessmentAttempts (one-to-many)
            builder.Entity<StudentAssessmentAttempt>()
                .HasOne(sa => sa.ApplicationUser)
                .WithMany(u => u.StudentAssessmentAttempts)
                .HasForeignKey(sa => sa.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Assessment -> StudentAssessmentAttempts (one-to-many)
            builder.Entity<StudentAssessmentAttempt>()
                .HasOne(sa => sa.Assessment)
                .WithMany(a => a.StudentAssessmentAttempts)
                .HasForeignKey(sa => sa.AssessmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // User (Student) -> StudentProgress (one-to-many)
            builder.Entity<StudentProgress>()
                .HasOne(sp => sp.ApplicationUser)
                .WithMany(u => u.StudentProgresses)
                .HasForeignKey(sp => sp.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson -> StudentProgress (one-to-many)
            builder.Entity<StudentProgress>()
                .HasOne(sp => sp.Lesson)
                .WithMany(l => l.StudentProgresses)
                .HasForeignKey(sp => sp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // User (Student) -> Enrollments (one-to-many)
            builder.Entity<Enrollment>()
                .HasOne(en => en.ApplicationUser)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(en => en.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Course -> Enrollments (one-to-many)
            builder.Entity<Enrollment>()
                .HasOne(en => en.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(en => en.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Payment -> Enrollments (optional one-to-many)
            builder.Entity<Enrollment>()
                .HasOne(en => en.Payment)
                .WithMany(p => p.Enrollments)
                .HasForeignKey(en => en.PaymentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // User (Student) -> Payments (one-to-many)
            builder.Entity<Payment>()
                .HasOne(p => p.ApplicationUser)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============ Unique Constraints ============
            builder.Entity<EducationalLevel>()
                .HasIndex(e => e.EducationalLevelName)
                .IsUnique();

            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            builder.Entity<Payment>()
                .HasIndex(p => p.ReferenceNumber)
                .IsUnique();
        }
    }
}
