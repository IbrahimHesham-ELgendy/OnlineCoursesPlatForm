using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class SectionRepository : GenericRepository<Section>, ISectionRepository
    {
        public SectionRepository(OcpDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Section>> GetByCourseAsync(Guid courseId) =>
            await DbSet.Where(s => s.CourseId == courseId).OrderBy(s => s.Order).ToListAsync();

        public async Task<int> GetNextOrderAsync(Guid courseId)
        {
            var maxOrder = await DbSet.Where(s => s.CourseId == courseId)
                .Select(s => (int?)s.Order).MaxAsync();
            return (maxOrder ?? 0) + 1;
        }
    }
}
