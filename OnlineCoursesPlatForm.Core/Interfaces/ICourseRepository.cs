using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetWithFullDetailsAsync(Guid id);
        Task<Course?> GetWithBasicInfoAsync(Guid id);
        Task<IReadOnlyList<Course>> GetByInstructorAsync(string instructorId);
        Task<bool> IsTitleUniqueForInstructorAsync(string title, string instructorId, Guid? excludeId = null);
    }
}
