using OnlineCoursesPlatForm.Application.DTO.Assignment;
using OnlineCoursesPlatForm.Application.DTO.Lesson;
using OnlineCoursesPlatForm.Application.DTO.Quiz;

namespace OnlineCoursesPlatForm.Application.DTO.Section
{
    public class SectionDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public int Order { get; set; }
        public List<LessonSummaryDto> Lessons { get; set; } = new();
        public List<QuizSummaryDto> Quizzes { get; set; } = new();
        public List<AssignmentSummaryDto> Assignments { get; set; } = new();
    }
}
