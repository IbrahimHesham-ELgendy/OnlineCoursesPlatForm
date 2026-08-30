using OnlineCoursesPlatForm.Application.DTO.Section;

namespace OnlineCoursesPlatForm.Application.DTO.Course
{
    public class CourseDetailsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? Language { get; set; }
        public string Level { get; set; } = default!;
        public string Status { get; set; } = default!;
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = default!;
        public string InstructorId { get; set; } = default!;
        public string InstructorName { get; set; } = default!;
        public List<SectionDto> Sections { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
