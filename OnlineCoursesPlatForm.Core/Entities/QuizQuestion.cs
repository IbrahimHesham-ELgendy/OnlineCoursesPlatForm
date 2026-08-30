using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Enums;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class QuizQuestion : BaseEntity
    {
        public string Text { get; set; } = default!;
        public QuestionType Type { get; set; }
        public int Order { get; set; }

        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = default!;

        public ICollection<QuizOption> Options { get; set; } = new List<QuizOption>();
    }
}
