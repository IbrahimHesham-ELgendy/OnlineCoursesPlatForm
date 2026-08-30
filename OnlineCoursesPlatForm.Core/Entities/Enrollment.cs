using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class Enrollment : BaseEntity
    {
        public string StudentId { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;

        public Guid CourseId { get; set; }
        public Course Course { get; set; } = default!;

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public decimal ProgressPercentage { get; set; }
        public DateTime? CompletedAt { get; set; }

        public ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
    }
}
