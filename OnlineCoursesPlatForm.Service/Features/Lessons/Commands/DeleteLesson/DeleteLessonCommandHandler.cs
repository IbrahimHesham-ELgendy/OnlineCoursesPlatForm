using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Lessons.Commands.DeleteLesson;
public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteLessonCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(DeleteLessonCommand request, CancellationToken cancellationToken)
    {
        var lesson = await _unitOfWork.Lessons.Query()
            .Include(l => l.Section).ThenInclude(s => s.Course)
            .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);

        if (lesson is null) return Result.Failure("Lesson not found.");
        if (lesson.Section.Course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to modify this course.");

        _unitOfWork.Lessons.Remove(lesson);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
