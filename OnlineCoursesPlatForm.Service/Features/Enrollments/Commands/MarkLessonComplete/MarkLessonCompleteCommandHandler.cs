using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.MarkLessonComplete;
public class MarkLessonCompleteCommandHandler : IRequestHandler<MarkLessonCompleteCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public MarkLessonCompleteCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(MarkLessonCompleteCommand request, CancellationToken cancellationToken)
    {
        var lesson = await _unitOfWork.Lessons.Query()
            .Include(l => l.Section)
            .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);
        if (lesson is null) return Result.Failure("Lesson not found.");

        var courseId = lesson.Section.CourseId;
        var enrollment = await _unitOfWork.Enrollments.GetByStudentAndCourseAsync(request.StudentId, courseId);
        if (enrollment is null) return Result.Failure("You are not enrolled in this course.");

        var progress = await _unitOfWork.LessonProgresses.GetAsync(enrollment.Id, request.LessonId);
        if (progress is null)
        {
            progress = new LessonProgress
            {
                EnrollmentId = enrollment.Id,
                LessonId = request.LessonId,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow
            };
            await _unitOfWork.LessonProgresses.AddAsync(progress);
        }
        else if (!progress.IsCompleted)
        {
            progress.IsCompleted = true;
            progress.CompletedAt = DateTime.UtcNow;
            _unitOfWork.LessonProgresses.Update(progress);
        }

        // Recalculate progress: completed lessons / total lessons across all sections in the course.
        var totalLessons = await _unitOfWork.Lessons.Query()
            .CountAsync(l => l.Section.CourseId == courseId, cancellationToken);
        var completedLessons = await _unitOfWork.LessonProgresses.GetCompletedCountAsync(enrollment.Id);

        enrollment.ProgressPercentage = totalLessons == 0 ? 0 : Math.Round((decimal)completedLessons / totalLessons * 100, 2);
        if (enrollment.ProgressPercentage >= 100 && enrollment.CompletedAt is null)
            enrollment.CompletedAt = DateTime.UtcNow;

        _unitOfWork.Enrollments.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
