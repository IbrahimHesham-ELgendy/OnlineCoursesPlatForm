using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Entities
{
    public class Section : BaseEntity
    {
        public string Title { get; set; } = default!;
        public int Order { get; set; }

        public Guid CourseId { get; set; }
        public Course Course { get; set; } = default!;

        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
