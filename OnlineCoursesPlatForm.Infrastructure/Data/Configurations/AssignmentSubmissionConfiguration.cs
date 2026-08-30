using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Infrastructure.Data.Configurations
{
    public class AssignmentSubmissionConfiguration : IEntityTypeConfiguration<AssignmentSubmission>
    {
        public void Configure(EntityTypeBuilder<AssignmentSubmission> builder)
        {
            builder.ToTable("AssignmentSubmissions");
            builder.Property(s => s.FileUrl).HasMaxLength(500);
            builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Student)
                .WithMany(u => u.AssignmentSubmissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.StudentId, s.AssignmentId }).IsUnique();
        }
    }
}
