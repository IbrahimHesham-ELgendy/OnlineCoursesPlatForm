using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class QuizAttemptAnswer : BaseEntity
    {
        public Guid QuizAttemptId { get; set; }
        public QuizAttempt QuizAttempt { get; set; } = default!;

        public Guid QuestionId { get; set; }
        public QuizQuestion Question { get; set; } = default!;

        public Guid SelectedOptionId { get; set; }
        public QuizOption SelectedOption { get; set; } = default!;

        public bool IsCorrect { get; set; }
    }
}
