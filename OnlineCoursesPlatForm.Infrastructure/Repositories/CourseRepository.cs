using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(OcpDbContext context) : base(context) { }

        public async Task<Course?> GetWithFullDetailsAsync(Guid id) =>
            await DbSet
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Sections.OrderBy(s => s.Order))
                    .ThenInclude(s => s.Lessons.OrderBy(l => l.Order))
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Quizzes)
                        .ThenInclude(q => q.Questions)
                            .ThenInclude(q => q.Options)
        .Include(c => c.Sections)
                    .ThenInclude(s => s.Assignments)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<Course?> GetWithBasicInfoAsync(Guid id) =>
            await DbSet.Include(c => c.Category).Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<IReadOnlyList<Course>> GetByInstructorAsync(string instructorId) =>
            await DbSet.Include(c => c.Category)
                .Where(c => c.InstructorId == instructorId)
        .ToListAsync();

        public async Task<bool> IsTitleUniqueForInstructorAsync(string title, string instructorId, Guid? excludeId = null)
        {
            var normalized = title.Trim().ToLower();
            return !await DbSet.AnyAsync(c =>
                c.InstructorId == instructorId &&
                c.Title.ToLower() == normalized &&
                (excludeId == null || c.Id != excludeId));
        }
    }
}
