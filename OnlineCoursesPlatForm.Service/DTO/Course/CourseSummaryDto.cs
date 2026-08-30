namespace OnlineCoursesPlatForm.Application.DTO.Course
{
    public class CourseSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string? ThumbnailUrl { get; set; }
        public string Level { get; set; } = default!;
        public string Status { get; set; } = default!;
        public string CategoryName { get; set; } = default!;
        public string InstructorName { get; set; } = default!;
        public int SectionsCount { get; set; }
    }
}
