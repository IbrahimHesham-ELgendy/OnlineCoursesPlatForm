namespace OnlineCoursesPlatForm.Application.DTO.Category
{
    public class CategorySummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int CoursesCount { get; set; }
    }
}
