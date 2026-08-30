namespace OnlineCoursesPlatForm.Application.DTO.User
{
    public class UserSummaryDto
    {
        public string Id { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
