using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class QuizOption : BaseEntity
    {
        public string Text { get; set; } = default!;
        public bool IsCorrect { get; set; }

        public Guid QuestionId { get; set; }
        public QuizQuestion Question { get; set; } = default!;
    }
}
