namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        ICourseRepository Courses { get; }
        ISectionRepository Sections { get; }
        ILessonRepository Lessons { get; }
        IQuizRepository Quizzes { get; }
        IAssignmentRepository Assignments { get; }
        IEnrollmentRepository Enrollments { get; }
        ILessonProgressRepository LessonProgresses { get; }
        IQuizAttemptRepository QuizAttempts { get; }
        IAssignmentSubmissionRepository AssignmentSubmissions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
