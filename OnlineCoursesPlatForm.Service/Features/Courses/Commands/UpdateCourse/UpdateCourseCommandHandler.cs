using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.UpdateCourse;
public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateCourseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.Id);
        if (course is null) return Result.Failure("Course not found.");
        if (course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to edit this course.");

        var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId);
        if (category is null) return Result.Failure("Category not found.");

        if (!await _unitOfWork.Courses.IsTitleUniqueForInstructorAsync(request.Title, request.RequestingInstructorId, request.Id))
            return Result.Failure("You already have a course with this title.");

        course.Title = request.Title.Trim();
        course.Description = request.Description;
        course.ThumbnailUrl = request.ThumbnailUrl;
        course.Language = request.Language;
        course.Level = request.Level;
        course.CategoryId = request.CategoryId;

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
