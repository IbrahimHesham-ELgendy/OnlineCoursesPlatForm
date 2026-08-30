using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Infrastructure.Data.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.Property(c => c.Title).IsRequired().HasMaxLength(300);
            builder.Property(c => c.Description).HasMaxLength(2000);
            builder.Property(c => c.ThumbnailUrl).HasMaxLength(500);
            builder.Property(c => c.Language).HasMaxLength(50);
            builder.Property(c => c.Level).HasConversion<string>().HasMaxLength(20);
            builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(c => new { c.InstructorId, c.Title })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasOne(c => c.Instructor)
                .WithMany(u => u.CoursesAsInstructor)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
