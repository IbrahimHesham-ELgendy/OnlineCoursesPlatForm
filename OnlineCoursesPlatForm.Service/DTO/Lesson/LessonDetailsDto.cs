namespace OnlineCoursesPlatForm.Application.DTO.Lesson
{
    public class LessonDetailsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
        public int DurationMinutes { get; set; }
        public int Order { get; set; }
        public Guid SectionId { get; set; }
    }
}
