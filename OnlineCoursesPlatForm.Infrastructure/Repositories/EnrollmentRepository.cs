using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(OcpDbContext context) : base(context) { }

        public async Task<bool> IsEnrolledAsync(string studentId, Guid courseId) =>
            await DbSet.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        public async Task<Enrollment?> GetWithDetailsAsync(Guid id) =>
            await DbSet.Include(e => e.Course).Include(e => e.Student)
                .Include(e => e.LessonProgresses)
                .FirstOrDefaultAsync(e => e.Id == id);

        public async Task<Enrollment?> GetByStudentAndCourseAsync(string studentId, Guid courseId) =>
            await DbSet.Include(e => e.LessonProgresses)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        public async Task<IReadOnlyList<Enrollment>> GetByStudentAsync(string studentId) =>
            await DbSet.Include(e => e.Course).Where(e => e.StudentId == studentId).ToListAsync();

        public async Task<IReadOnlyList<Enrollment>> GetByCourseAsync(Guid courseId) =>
            await DbSet.Include(e => e.Student).Where(e => e.CourseId == courseId).ToListAsync();
    }
}
