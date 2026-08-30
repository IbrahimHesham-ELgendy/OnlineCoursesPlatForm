using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class Assignment : BaseEntity
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public int Order { get; set; }

        public Guid SectionId { get; set; }
        public Section Section { get; set; } = default!;

        public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
    }
}
