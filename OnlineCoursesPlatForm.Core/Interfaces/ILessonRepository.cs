using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface ILessonRepository : IGenericRepository<Lesson>
    {
        Task<IReadOnlyList<Lesson>> GetBySectionAsync(Guid sectionId);
        Task<int> GetNextOrderAsync(Guid sectionId);
    }
}
