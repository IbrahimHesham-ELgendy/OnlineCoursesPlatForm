using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class LessonProgressRepository : GenericRepository<LessonProgress>, ILessonProgressRepository
    {
        public LessonProgressRepository(OcpDbContext context) : base(context) { }

        public async Task<LessonProgress?> GetAsync(Guid enrollmentId, Guid lessonId) =>
            await DbSet.FirstOrDefaultAsync(p => p.EnrollmentId == enrollmentId && p.LessonId == lessonId);

        public async Task<int> GetCompletedCountAsync(Guid enrollmentId) =>
            await DbSet.CountAsync(p => p.EnrollmentId == enrollmentId && p.IsCompleted);
    }
}
