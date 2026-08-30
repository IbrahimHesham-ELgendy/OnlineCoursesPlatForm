using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IAssignmentRepository : IGenericRepository<Assignment>
    {
        Task<Assignment?> GetWithSubmissionsAsync(Guid id);
    }
}
