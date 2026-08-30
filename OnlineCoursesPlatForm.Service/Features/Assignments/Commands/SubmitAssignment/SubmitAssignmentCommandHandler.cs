using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.SubmitAssignment;
public class SubmitAssignmentCommandHandler : IRequestHandler<SubmitAssignmentCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SubmitAssignmentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(SubmitAssignmentCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _unitOfWork.Assignments.GetByIdAsync(request.AssignmentId);
        if (assignment is null) return Result<Guid>.Failure("Assignment not found.");

        var existing = await _unitOfWork.AssignmentSubmissions.GetByStudentAndAssignmentAsync(request.StudentId, request.AssignmentId);
        if (existing is not null)
            return Result<Guid>.Failure("You have already submitted this assignment.");

        var submission = new AssignmentSubmission
        {
            AssignmentId = request.AssignmentId,
            StudentId = request.StudentId,
            SubmissionText = request.SubmissionText,
            FileUrl = request.FileUrl,
            Status = SubmissionStatus.Pending,
            SubmittedAt = DateTime.UtcNow
        };

        await _unitOfWork.AssignmentSubmissions.AddAsync(submission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(submission.Id);
    }
}
