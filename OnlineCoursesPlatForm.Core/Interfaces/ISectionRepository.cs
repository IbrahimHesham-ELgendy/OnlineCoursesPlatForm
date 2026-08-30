using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface ISectionRepository : IGenericRepository<Section>
    {
        Task<IReadOnlyList<Section>> GetByCourseAsync(Guid courseId);
        Task<int> GetNextOrderAsync(Guid courseId);
    }

}
