using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class AssignmentSubmissionRepository : GenericRepository<AssignmentSubmission>, IAssignmentSubmissionRepository
    {
        public AssignmentSubmissionRepository(OcpDbContext context) : base(context) { }

        public async Task<AssignmentSubmission?> GetByStudentAndAssignmentAsync(string studentId, Guid assignmentId) =>
            await DbSet.FirstOrDefaultAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId);

        public async Task<IReadOnlyList<AssignmentSubmission>> GetByAssignmentAsync(Guid assignmentId) =>
            await DbSet.Include(s => s.Student).Where(s => s.AssignmentId == assignmentId).ToListAsync();
    }
}
