using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface ILessonProgressRepository : IGenericRepository<LessonProgress>
    {
        Task<LessonProgress?> GetAsync(Guid enrollmentId, Guid lessonId);
        Task<int> GetCompletedCountAsync(Guid enrollmentId);
    }
}
