using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IAssignmentSubmissionRepository : IGenericRepository<AssignmentSubmission>
    {
        Task<AssignmentSubmission?> GetByStudentAndAssignmentAsync(string studentId, Guid assignmentId);
        Task<IReadOnlyList<AssignmentSubmission>> GetByAssignmentAsync(Guid assignmentId);
    }
}
