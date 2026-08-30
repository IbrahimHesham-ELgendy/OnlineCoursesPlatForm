using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.CreateCourse;
public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateCourseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId);
        if (category is null) return Result<Guid>.Failure("Category not found.");

        if (!await _unitOfWork.Courses.IsTitleUniqueForInstructorAsync(request.Title, request.InstructorId))
            return Result<Guid>.Failure("You already have a course with this title.");

        var course = new Course
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            ThumbnailUrl = request.ThumbnailUrl,
            Language = request.Language,
            Level = request.Level,
            Status = CourseStatus.Draft,
            CategoryId = request.CategoryId,
            InstructorId = request.InstructorId
        };

        await _unitOfWork.Courses.AddAsync(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(course.Id);
    }
}
