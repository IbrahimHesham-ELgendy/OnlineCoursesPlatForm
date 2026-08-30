using Microsoft.EntityFrameworkCore.Storage;
using OnlineCoursesPlatForm.Core.Interfaces;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OcpDbContext _context;
        private IDbContextTransaction? _transaction;

        private ICategoryRepository? _categories;
        private ICourseRepository? _courses;
        private ISectionRepository? _sections;
        private ILessonRepository? _lessons;
        private IQuizRepository? _quizzes;
        private IAssignmentRepository? _assignments;
        private IEnrollmentRepository? _enrollments;
        private ILessonProgressRepository? _lessonProgresses;
        private IQuizAttemptRepository? _quizAttempts;
        private IAssignmentSubmissionRepository? _assignmentSubmissions;

        public UnitOfWork(OcpDbContext context) => _context = context;

        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
        public ICourseRepository Courses => _courses ??= new CourseRepository(_context);
        public ISectionRepository Sections => _sections ??= new SectionRepository(_context);
        public ILessonRepository Lessons => _lessons ??= new LessonRepository(_context);
        public IQuizRepository Quizzes => _quizzes ??= new QuizRepository(_context);
        public IAssignmentRepository Assignments => _assignments ??= new AssignmentRepository(_context);
        public IEnrollmentRepository Enrollments => _enrollments ??= new EnrollmentRepository(_context);
        public ILessonProgressRepository LessonProgresses => _lessonProgresses ??= new LessonProgressRepository(_context);
        public IQuizAttemptRepository QuizAttempts => _quizAttempts ??= new QuizAttemptRepository(_context);
        public IAssignmentSubmissionRepository AssignmentSubmissions => _assignmentSubmissions ??= new AssignmentSubmissionRepository(_context);

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            _context.SaveChangesAsync(cancellationToken);

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default) =>
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (_transaction is not null) await _transaction.CommitAsync(cancellationToken);
            }
            finally { await DisposeTransactionAsync(); }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (_transaction is not null) await _transaction.RollbackAsync(cancellationToken);
            }
            finally { await DisposeTransactionAsync(); }
        }

        private async Task DisposeTransactionAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
