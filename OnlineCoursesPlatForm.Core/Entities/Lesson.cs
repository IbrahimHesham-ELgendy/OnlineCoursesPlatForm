using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
        public int DurationMinutes { get; set; }
        public int Order { get; set; }

        public Guid SectionId { get; set; }
        public Section Section { get; set; } = default!;

        public ICollection<LessonProgress> ProgressRecords { get; set; } = new List<LessonProgress>();
    }
}
