using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.DeleteCourse;
public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteCourseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId);
        if (course is null) return Result.Failure("Course not found.");
        if (course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to delete this course.");

        var enrollments = await _unitOfWork.Enrollments.GetByCourseAsync(request.CourseId);
        if (enrollments.Any())
            return Result.Failure("Cannot delete a course that already has enrolled students.");

        _unitOfWork.Courses.Remove(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
