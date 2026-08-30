using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.CreateAssignment;
public class CreateAssignmentCommandHandler : IRequestHandler<CreateAssignmentCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateAssignmentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(CreateAssignmentCommand request, CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.Sections.Query()
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null) return Result<Guid>.Failure("Section not found.");
        if (section.Course.InstructorId != request.RequestingInstructorId)
            return Result<Guid>.Failure("You are not allowed to modify this course.");

        var assignment = new Assignment { SectionId = request.SectionId, Title = request.Title.Trim(), Description = request.Description, Order = 1 };
        await _unitOfWork.Assignments.AddAsync(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(assignment.Id);
    }
}
