using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.PublishCourse;
public class PublishCourseCommandHandler : IRequestHandler<PublishCourseCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public PublishCourseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(PublishCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetWithFullDetailsAsync(request.CourseId);
        if (course is null) return Result.Failure("Course not found.");
        if (course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to publish this course.");

        if (!course.Sections.Any())
            return Result.Failure("Cannot publish a course with no sections.");
        if (!course.Sections.Any(s => s.Lessons.Any()))
            return Result.Failure("Cannot publish a course with no lessons.");

        course.Status = CourseStatus.Published;
        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
