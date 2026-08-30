using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class AssignmentSubmission : BaseEntity
    {
        public Guid AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = default!;

        public string StudentId { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;

        public string? SubmissionText { get; set; }
        public string? FileUrl { get; set; }
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Pending;
        public string? Feedback { get; set; }
        public int? Grade { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
