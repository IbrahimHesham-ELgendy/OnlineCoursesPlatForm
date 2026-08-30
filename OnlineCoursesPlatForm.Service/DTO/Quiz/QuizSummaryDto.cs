namespace OnlineCoursesPlatForm.Application.DTO.Quiz
{
    public class QuizSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public int QuestionsCount { get; set; }
    }
}
