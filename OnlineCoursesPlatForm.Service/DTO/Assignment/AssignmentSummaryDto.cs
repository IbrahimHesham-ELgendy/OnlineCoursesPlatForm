namespace OnlineCoursesPlatForm.Application.DTO.Assignment
{
    public class AssignmentSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
    }
}
