using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Infrastructure.Data
{
    public class OcpDbContext : IdentityDbContext<ApplicationUser>
    {
        public OcpDbContext(DbContextOptions<OcpDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizOption> QuizOptions => Set<QuizOption>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<QuizAttemptAnswer> QuizAttemptAnswers => Set<QuizAttemptAnswer>();
        public DbSet<Assignment> Assignments => Set<Assignment>();
        public DbSet<AssignmentSubmission> AssignmentSubmissions => Set<AssignmentSubmission>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(OcpDbContext).Assembly);

            builder.Entity<Category>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Course>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Section>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Lesson>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Quiz>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<QuizQuestion>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<QuizOption>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<QuizAttempt>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<QuizAttemptAnswer>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Assignment>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<AssignmentSubmission>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Enrollment>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<LessonProgress>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<ApplicationUser>().HasQueryFilter(u => !u.IsDeleted);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            StampTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void StampTimestamps()
        {
            var now = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;
                        break;
                }
            }
        }
    }
}
