using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.EnrollInCourse;
public class EnrollInCourseCommandHandler : IRequestHandler<EnrollInCourseCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public EnrollInCourseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(EnrollInCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId);
        if (course is null) return Result<Guid>.Failure("Course not found.");
        if (course.Status != CourseStatus.Published)
            return Result<Guid>.Failure("This course is not available for enrollment.");

        if (await _unitOfWork.Enrollments.IsEnrolledAsync(request.StudentId, request.CourseId))
            return Result<Guid>.Failure("You are already enrolled in this course.");

        var enrollment = new Enrollment { StudentId = request.StudentId, CourseId = request.CourseId, EnrolledAt = DateTime.UtcNow };
        await _unitOfWork.Enrollments.AddAsync(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(enrollment.Id);
    }
}
