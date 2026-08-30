using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class QuizAttempt : BaseEntity
    {
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = default!;

        public string StudentId { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;

        public decimal ScorePercentage { get; set; }
        public bool IsPassed { get; set; }
        public DateTime AttemptedAt { get; set; }

        public ICollection<QuizAttemptAnswer> Answers { get; set; } = new List<QuizAttemptAnswer>();
    }
}
