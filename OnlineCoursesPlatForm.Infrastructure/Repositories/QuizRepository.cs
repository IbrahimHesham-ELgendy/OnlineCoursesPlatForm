using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class QuizRepository : GenericRepository<Quiz>, IQuizRepository
    {
        public QuizRepository(OcpDbContext context) : base(context) { }

        public async Task<Quiz?> GetWithQuestionsAsync(Guid id) =>
            await DbSet.Include(q => q.Questions.OrderBy(x => x.Order))
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);
    }
}
