namespace OnlineCoursesPlatForm.Application.DTO.Quiz
{
    public class QuizQuestionForStudentDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = default!;
        public string Type { get; set; } = default!;
        public List<QuizOptionForStudentDto> Options { get; set; } = new();
    }
}
