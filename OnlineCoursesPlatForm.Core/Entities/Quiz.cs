using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    namespace OnlineCoursesPlatForm.Core.Entities
    {
        public class Quiz : BaseEntity
        {
            public string Title { get; set; } = default!;
            public int Order { get; set; }
            public int PassingScorePercentage { get; set; } = 60;

            public Guid SectionId { get; set; }
            public Section Section { get; set; } = default!;

            public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
            public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
        }
    }
}
