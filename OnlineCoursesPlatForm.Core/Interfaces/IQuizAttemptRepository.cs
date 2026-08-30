using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IQuizAttemptRepository : IGenericRepository<QuizAttempt>
    {
        Task<QuizAttempt?> GetWithAnswersAsync(Guid id);
        Task<IReadOnlyList<QuizAttempt>> GetByStudentAndQuizAsync(string studentId, Guid quizId);
    }
}
