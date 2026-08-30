using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Application.Features.Sections.Commands.DeleteSection;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OCP.Application.Features.Sections.Commands.DeleteSection;
public class DeleteSectionCommandHandler : IRequestHandler<DeleteSectionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteSectionCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.Sections.Query()
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null) return Result.Failure("Section not found.");
        if (section.Course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to modify this course.");

        _unitOfWork.Sections.Remove(section);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
