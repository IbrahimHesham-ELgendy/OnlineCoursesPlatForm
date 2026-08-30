using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class LessonProgress : BaseEntity
    {
        public Guid EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; } = default!;

        public Guid LessonId { get; set; }
        public Lesson Lesson { get; set; } = default!;

        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
