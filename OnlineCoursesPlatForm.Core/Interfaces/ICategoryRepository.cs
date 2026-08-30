using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null);
        Task<bool> HasCoursesAsync(Guid categoryId);
    }
}
