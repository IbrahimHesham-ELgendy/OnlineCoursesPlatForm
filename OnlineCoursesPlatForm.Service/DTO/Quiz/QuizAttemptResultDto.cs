namespace OnlineCoursesPlatForm.Application.DTO.Quiz
{
    public class QuizAttemptResultDto
    {
        public Guid Id { get; set; }
        public decimal ScorePercentage { get; set; }
        public bool IsPassed { get; set; }
        public int CorrectQuestionsCount { get; set; }
        public int TotalQuestionsCount { get; set; }
        public DateTime AttemptedAt { get; set; }
    }
}
