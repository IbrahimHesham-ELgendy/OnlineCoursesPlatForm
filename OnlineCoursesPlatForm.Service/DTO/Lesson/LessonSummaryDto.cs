namespace OnlineCoursesPlatForm.Application.DTO.Lesson
{
    public class LessonSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public int Order { get; set; }
    }
}
