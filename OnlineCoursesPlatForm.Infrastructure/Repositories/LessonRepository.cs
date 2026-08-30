using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class LessonRepository : GenericRepository<Lesson>, ILessonRepository
    {
        public LessonRepository(OcpDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Lesson>> GetBySectionAsync(Guid sectionId) =>
            await DbSet.Where(l => l.SectionId == sectionId).OrderBy(l => l.Order).ToListAsync();

        public async Task<int> GetNextOrderAsync(Guid sectionId)
        {
            var maxOrder = await DbSet.Where(l => l.SectionId == sectionId)
                .Select(l => (int?)l.Order).MaxAsync();
            return (maxOrder ?? 0) + 1;
        }
    }
}
