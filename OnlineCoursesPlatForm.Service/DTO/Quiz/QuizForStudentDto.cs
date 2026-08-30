namespace OnlineCoursesPlatForm.Application.DTO.Quiz
{
    public class QuizForStudentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public int PassingScorePercentage { get; set; }
        public List<QuizQuestionForStudentDto> Questions { get; set; } = new();
    }
}
