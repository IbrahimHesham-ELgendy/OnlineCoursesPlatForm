namespace OnlineCoursesPlatForm.Application.DTO.Enrollment
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = default!;
        public DateTime EnrolledAt { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
