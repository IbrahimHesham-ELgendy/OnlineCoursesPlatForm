using OnlineCoursesPlatForm.Core.Entities;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IEnrollmentRepository : IGenericRepository<Enrollment>
    {
        Task<bool> IsEnrolledAsync(string studentId, Guid courseId);
        Task<Enrollment?> GetWithDetailsAsync(Guid id);
        Task<Enrollment?> GetByStudentAndCourseAsync(string studentId, Guid courseId);
        Task<IReadOnlyList<Enrollment>> GetByStudentAsync(string studentId);
        Task<IReadOnlyList<Enrollment>> GetByCourseAsync(Guid courseId);
    }
}
