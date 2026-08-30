namespace OnlineCoursesPlatForm.Application.DTO.Assignment
{
    public class AssignmentSubmissionDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string StudentId { get; set; } = default!;
        public string StudentName { get; set; } = default!;
        public string? SubmissionText { get; set; }
        public string? FileUrl { get; set; }
        public string Status { get; set; } = default!;
        public string? Feedback { get; set; }
        public int? Grade { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
