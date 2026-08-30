using Microsoft.AspNetCore.Identity;
using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Identity;

public class ApplicationUser : IdentityUser, OnlineCoursesPlatForm.Core.Common.IAuditableEntity
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Instructor side.
    public ICollection<Course> CoursesAsInstructor { get; set; } = new List<Course>();

    // Student side.
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    public ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();
}
