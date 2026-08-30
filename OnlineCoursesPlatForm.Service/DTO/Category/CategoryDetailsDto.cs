namespace OnlineCoursesPlatForm.Application.DTO.Category
{
    public class CategoryDetailsDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
