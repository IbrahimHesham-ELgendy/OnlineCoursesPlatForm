namespace OnlineCoursesPlatForm.Application.DTO.User
{
    public class InstructorSummaryDto
    {
        public string Id { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string? Bio { get; set; }
        public int CoursesCount { get; set; }
    }
}
