using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Sections.Commands.CreateSection;
public class CreateSectionCommandHandler : IRequestHandler<CreateSectionCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateSectionCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(CreateSectionCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId);
        if (course is null) return Result<Guid>.Failure("Course not found.");
        if (course.InstructorId != request.RequestingInstructorId)
            return Result<Guid>.Failure("You are not allowed to modify this course.");

        var order = await _unitOfWork.Sections.GetNextOrderAsync(request.CourseId);
        var section = new Section { CourseId = request.CourseId, Title = request.Title.Trim(), Order = order };

        await _unitOfWork.Sections.AddAsync(section);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(section.Id);
    }
}
