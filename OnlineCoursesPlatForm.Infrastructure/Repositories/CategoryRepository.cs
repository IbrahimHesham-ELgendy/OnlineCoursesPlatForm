using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(OcpDbContext context) : base(context) { }

        public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null)
        {
            var normalized = name.Trim().ToLower();
            return !await DbSet.AnyAsync(c =>
                c.Name.ToLower() == normalized && (excludeId == null || c.Id != excludeId));
        }

        public async Task<bool> HasCoursesAsync(Guid categoryId) =>
            await Context.Courses.AnyAsync(c => c.CategoryId == categoryId);
    }
}
