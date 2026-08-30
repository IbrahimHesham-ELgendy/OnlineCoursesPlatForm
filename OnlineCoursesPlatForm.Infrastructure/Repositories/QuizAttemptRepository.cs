using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class QuizAttemptRepository : GenericRepository<QuizAttempt>, IQuizAttemptRepository
    {
        public QuizAttemptRepository(OcpDbContext context) : base(context) { }

        public async Task<QuizAttempt?> GetWithAnswersAsync(Guid id) =>
            await DbSet.Include(a => a.Answers).ThenInclude(ans => ans.Question)
                .Include(a => a.Answers).ThenInclude(ans => ans.SelectedOption)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<IReadOnlyList<QuizAttempt>> GetByStudentAndQuizAsync(string studentId, Guid quizId) =>
            await DbSet.Where(a => a.StudentId == studentId && a.QuizId == quizId)
                .OrderByDescending(a => a.AttemptedAt)
                .ToListAsync();
    }
}
