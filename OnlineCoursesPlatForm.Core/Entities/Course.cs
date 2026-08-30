using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class Course : BaseEntity
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? Language { get; set; }
        public CourseLevel Level { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.Draft;

        public string InstructorId { get; set; } = default!;
        public ApplicationUser Instructor { get; set; } = default!;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
