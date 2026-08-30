using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IQuizRepository : IGenericRepository<Quiz>
    {
        Task<Quiz?> GetWithQuestionsAsync(Guid id);
    }
}
